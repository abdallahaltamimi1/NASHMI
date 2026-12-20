using System.Text.Json;
using Autofac.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Domain.Catalog;
using Nop.Core.Infrastructure;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Seo;
using Nop.Web.Framework.Infrastructure.Extensions;

// One-off local tool. No listening socket, installer, migration, or storefront endpoint.
var root = @"C:\Projects\NASHMI";
var directory = Path.Combine(root, "Database", "Phase2B");
var web = Path.Combine(root, "Source", "src", "Presentation", "Nop.Web");
var mode = args.SingleOrDefault() ?? "verify";
if (mode is not ("seed" or "verify" or "rollback")) throw new Exception("Use seed, verify or rollback.");
var options = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(web, "App_Data", "appsettings.json")));
var connectionString = config.RootElement.GetProperty("ConnectionStrings").GetProperty("ConnectionString").GetString()!;
var connection = new SqlConnectionStringBuilder(connectionString);
if (connection.InitialCatalog != "NASHMI_Development" || connection.DataSource != "localhost" || !connection.IntegratedSecurity)
    throw new Exception("Refusing to run: expected localhost / NASHMI_Development / Windows Authentication.");
await using var sql = new SqlConnection(connectionString);
await sql.OpenAsync();
async Task<int> Count(string query)
{
    await using var command = new SqlCommand(query, sql);
    return Convert.ToInt32(await command.ExecuteScalarAsync());
}
if (mode == "seed")
{
    var backup = Path.Combine(directory, "before-catalog.bak");
    if (!File.Exists(backup)) throw new Exception("Pre-import backup is required.");
    await using var verifyBackup = new SqlCommand("RESTORE VERIFYONLY FROM DISK=N'C:\\Projects\\NASHMI\\Database\\Phase2B\\before-catalog.bak' WITH CHECKSUM", sql) { CommandTimeout = 120 };
    await verifyBackup.ExecuteNonQueryAsync();
    Console.WriteLine("Guard passed: development database and backup checksum verified.");
}
var manifest = JsonSerializer.Deserialize<List<Item>>(File.ReadAllText(Path.Combine(directory, "catalog.json")), options)!;
if (manifest.Count != 60 || manifest.Select(i => i.Sku).Distinct().Count() != 60 || manifest.GroupBy(i => i.Code).Any(g => g.Count() != 15))
    throw new Exception("Manifest must contain exactly 60 distinct SKUs, 15 per approved category.");
var ledgerPath = Path.Combine(directory, "created-records.json");
var ledger = File.Exists(ledgerPath) ? JsonSerializer.Deserialize<Ledger>(File.ReadAllText(ledgerPath), options)! : new Ledger();
void SaveLedger()
{
    var temporary = ledgerPath + ".tmp";
    File.WriteAllText(temporary, JsonSerializer.Serialize(ledger, options));
    File.Move(temporary, ledgerPath, true);
}

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    ApplicationName = typeof(Nop.Web.Program).Assembly.FullName,
    ContentRootPath = web, WebRootPath = Path.Combine(web, "wwwroot"), EnvironmentName = "Development"
});
builder.Configuration.AddJsonFile(NopConfigurationDefaults.AppSettingsFilePath, true, false);
builder.Configuration.AddEnvironmentVariables();
if (builder.Configuration.GetConnectionString("ConnectionString") != connectionString)
    throw new Exception("Refusing configuration override: effective database must match the guarded local settings.");
builder.Services.ConfigureApplicationSettings(builder);
if (Singleton<AppSettings>.Instance.Get<CommonConfig>().UseAutofac)
    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
else builder.Host.UseDefaultServiceProvider(o => { o.ValidateScopes = false; o.ValidateOnBuild = true; });
var engine = new CatalogEngine();
EngineContext.Replace(engine);
builder.Services.ConfigureApplicationServices(builder);
await using var app = builder.Build();
// Set the native service locator without configuring/running request middleware or startup events.
engine.Bind(app.Services);
using var scope = app.Services.CreateScope();
T Service<T>() where T : notnull => scope.ServiceProvider.GetRequiredService<T>();
var http = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
http.Request.Host = new HostString("localhost", 59580);
http.Request.Scheme = "http";
Service<IHttpContextAccessor>().HttpContext = http;
var products = Service<IProductService>();
var categories = Service<ICategoryService>();
var attributes = Service<IProductAttributeService>();
var parser = Service<IProductAttributeParser>();
var specifications = Service<ISpecificationAttributeService>();
var localized = Service<ILocalizedEntityService>();
var languages = await Service<ILanguageService>().GetAllLanguagesAsync(showHidden: true);
var english = languages.Single(l => l.UniqueSeoCode == "en").Id;
var arabic = languages.Single(l => l.UniqueSeoCode == "ar").Id;
var tags = Service<IProductTagService>();
var pictures = Service<IPictureService>();
var urls = Service<IUrlRecordService>();
var settings = Service<ISettingService>();
var categoryMap = new Dictionary<string, Category>();
async Task Setting(string key, string value)
{
    if (!ledger.Settings.ContainsKey(key))
    {
        ledger.Settings[key] = (await settings.GetSettingAsync(key))?.Value;
        SaveLedger();
    }
    await settings.SetSettingAsync(key, value);
}

if (mode == "rollback")
{
    // Native soft deletion keeps an audit trail; never touch other SKUs or restore the whole DB.
    if (ledger.Products.Count == 0) throw new Exception("No Phase 2B ownership ledger found.");
    var ids = string.Join(',', ledger.Products.Values);
    if (await Count($"SELECT COUNT(*) FROM OrderItem WHERE ProductId IN ({ids})") != 0)
        throw new Exception("Rollback refused: Phase 2B products are referenced by orders. Review manually.");
    foreach (var (sku, id) in ledger.Products)
    {
        var product = await products.GetProductByIdAsync(id);
        if (product == null || product.Deleted) continue;
        if (product.Sku != sku) throw new Exception("Ownership changed; rollback refused.");
        await products.DeleteProductAsync(product);
    }
    foreach (var id in ledger.Categories)
    {
        var remaining = await categories.GetProductCategoriesByCategoryIdAsync(id, showHidden: true);
        if (remaining.Any(p => !ledger.Products.ContainsValue(p.ProductId))) continue;
        var category = await categories.GetCategoryByIdAsync(id);
        if (category != null && !category.Deleted) await categories.DeleteCategoryAsync(category);
    }
    foreach (var (key, value) in ledger.Settings)
    {
        if (value != null) await settings.SetSettingAsync(key, value);
        else if (await settings.GetSettingAsync(key) is { } setting) await settings.DeleteSettingAsync(setting);
    }
    ledger.RolledBack = true;
    SaveLedger();
    Console.WriteLine("Phase 2B products/categories soft-deleted; previous settings restored. Shared attributes, tags and pictures retained for audit/recovery.");
    return;
}

if (mode == "seed")
{
    if (ledger.RolledBack) throw new Exception("This import was rolled back. Review its ledger before a new import.");
    var beforeTags = (await tags.GetAllProductTagsAsync()).Select(t => t.Id).ToHashSet();
    foreach (var group in manifest.GroupBy(i => i.Code))
    {
        var item = group.First();
        var category = (await categories.GetAllCategoriesAsync(showHidden: true)).SingleOrDefault(c => c.Name == item.Category && c.ParentCategoryId == 0);
        if (category == null)
        {
            category = new Category { Name = item.Category, CategoryTemplateId = 1, Published = true, ShowOnHomepage = true,
                PageSize = 12, AllowCustomersToSelectPageSize = true, PageSizeOptions = "12,24,36", PriceRangeFiltering = true,
                DisplayOrder = categoryMap.Count + 1, CreatedOnUtc = DateTime.UtcNow, UpdatedOnUtc = DateTime.UtcNow,
                Description = $"<p>Explore the NASHMI {item.Category.ToLowerInvariant()} development collection.</p>" };
            await categories.InsertCategoryAsync(category);
            ledger.Categories.Add(category.Id); SaveLedger();
            await localized.SaveLocalizedValueAsync(category, c => c.Name, item.ArabicCategory, arabic);
            await localized.SaveLocalizedValueAsync(category, c => c.Description, $"<p>اكتشف مختارات نشمي من {item.ArabicCategory} في كتالوج التطوير.</p>", arabic);
            await urls.SaveSlugAsync(category, item.Category.ToLowerInvariant(), 0);
        }
        categoryMap[group.Key] = category;
        await Setting($"nashmi.category.{item.Category.ToLowerInvariant()}.id", category.Id.ToString());
    }
    var size = (await attributes.GetAllProductAttributesAsync("Size")).FirstOrDefault(a => a.Name == "Size");
    if (size == null)
    {
        size = new ProductAttribute { Name = "Size", Description = "Development size selection; confirm final fit before commercial use." };
        await attributes.InsertProductAttributeAsync(size); ledger.Attributes.Add(size.Id); SaveLedger();
        await localized.SaveLocalizedValueAsync(size, a => a.Name, "المقاس", arabic);
    }
    async Task AddSpec(Product product, string name, string nameAr, string value, string valueAr)
    {
        var attribute = (await specifications.GetSpecificationAttributesByNameAsync(name)).FirstOrDefault(a => a.Name == name);
        if (attribute == null)
        {
            attribute = new SpecificationAttribute { Name = name, DisplayOrder = name == "Collection" ? 0 : name == "Color" ? 1 : 2 };
            await specifications.InsertSpecificationAttributeAsync(attribute); ledger.Specifications.Add(attribute.Id); SaveLedger();
            await localized.SaveLocalizedValueAsync(attribute, a => a.Name, nameAr, arabic);
        }
        var option = (await specifications.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(attribute.Id)).FirstOrDefault(o => o.Name == value);
        if (option == null)
        {
            option = new SpecificationAttributeOption { SpecificationAttributeId = attribute.Id, Name = value };
            await specifications.InsertSpecificationAttributeOptionAsync(option);
            await localized.SaveLocalizedValueAsync(option, o => o.Name, valueAr, arabic);
        }
        if (!(await specifications.GetProductSpecificationAttributesAsync(product.Id)).Any(s => s.SpecificationAttributeOptionId == option.Id))
            await specifications.InsertProductSpecificationAttributeAsync(new ProductSpecificationAttribute { ProductId = product.Id,
                SpecificationAttributeOptionId = option.Id, AttributeType = SpecificationAttributeType.Option, AllowFiltering = true, ShowOnProductPage = true });
    }
    foreach (var item in manifest)
    {
        var product = await products.GetProductBySkuAsync(item.Sku);
        if (product != null && ledger.Completed.Contains(item.Sku)) continue; // Preserve subsequent admin edits.
        if (product != null && (!ledger.Products.TryGetValue(item.Sku, out var ownedId) || product.Id != ownedId))
            throw new Exception($"SKU {item.Sku} exists outside this import. Refusing to overwrite it.");
        if (product == null)
        {
            product = new Product { Sku = item.Sku, Name = item.Name, ShortDescription = item.ShortDescription, FullDescription = item.FullDescription,
                Price = item.Price, ProductType = ProductType.SimpleProduct, ProductTemplateId = 1, VisibleIndividually = true, Published = true,
                IsShipEnabled = true, AllowCustomerReviews = true, ShowOnHomepage = item.Featured, MarkAsNew = item.IsNew,
                OrderMinimumQuantity = 1, OrderMaximumQuantity = 100, DisplayStockAvailability = true, DisplayStockQuantity = true,
                ManageInventoryMethod = item.Sizes.Count > 0 ? ManageInventoryMethod.ManageStockByAttributes : ManageInventoryMethod.ManageStock,
                StockQuantity = item.Sizes.Count > 0 ? 0 : 10, AllowAddingOnlyExistingAttributeCombinations = item.Sizes.Count > 0,
                BackorderMode = BackorderMode.NoBackorders, LowStockActivity = LowStockActivity.DisableBuyButton, MinStockQuantity = 0,
                CreatedOnUtc = DateTime.UtcNow, UpdatedOnUtc = DateTime.UtcNow, MetaTitle = item.Name + " | NASHMI", MetaDescription = item.ShortDescription,
                AdminComment = "Phase2B; DEVELOPMENT prices/stock. " + item.ImageLimitation + " Trademark/crest commercial authorization requires confirmation." };
            await products.InsertProductAsync(product);
            ledger.Products[item.Sku] = product.Id; SaveLedger();
        }
        await localized.SaveLocalizedValueAsync(product, p => p.Name, item.ArabicName, arabic);
        await localized.SaveLocalizedValueAsync(product, p => p.ShortDescription, item.ArabicShortDescription, arabic);
        await localized.SaveLocalizedValueAsync(product, p => p.FullDescription, item.ArabicFullDescription, arabic);
        await localized.SaveLocalizedValueAsync(product, p => p.MetaTitle, item.ArabicName + " | نشمي", arabic);
        await localized.SaveLocalizedValueAsync(product, p => p.MetaDescription, item.ArabicShortDescription, arabic);
        await urls.SaveSlugAsync(product, await urls.ValidateSeNameAsync(product, item.Slug, item.Name, true), 0);
        if (!(await categories.GetProductCategoriesByProductIdAsync(product.Id, true)).Any(c => c.CategoryId == categoryMap[item.Code].Id))
            await categories.InsertProductCategoryAsync(new ProductCategory { ProductId = product.Id, CategoryId = categoryMap[item.Code].Id, DisplayOrder = int.Parse(item.Sku[^3..]) });
        var productTags = new List<string> { item.Collection };
        if (item.Gold) productTags.Add("Gold Edition");
        if (item.Retro) productTags.Add("Retro Collection");
        await tags.UpdateProductTagsAsync(product, productTags.ToArray());
        await AddSpec(product, "Collection", "المجموعة", item.Collection, item.ArabicCollection);
        await AddSpec(product, "Color", "اللون", item.Color, item.ArabicColor);
        await AddSpec(product, "Product type", "نوع المنتج", item.Category, item.ArabicCategory);
        foreach (var availableSize in item.Sizes.DefaultIfEmpty("One Size"))
            await AddSpec(product, "Size", "المقاس", availableSize, availableSize == "One Size" ? "مقاس واحد" : availableSize);
        if (item.Sizes.Count > 0)
        {
            var mapping = (await attributes.GetProductAttributeMappingsByProductIdAsync(product.Id)).FirstOrDefault(m => m.ProductAttributeId == size.Id);
            if (mapping == null)
            {
                mapping = new ProductAttributeMapping { ProductId = product.Id, ProductAttributeId = size.Id, IsRequired = true,
                    AttributeControlType = AttributeControlType.DropdownList, TextPrompt = item.Code == "FTW" ? "Select EU size" : "Select size" };
                await attributes.InsertProductAttributeMappingAsync(mapping);
                await localized.SaveLocalizedValueAsync(mapping, m => m.TextPrompt, item.Code == "FTW" ? "اختر المقاس الأوروبي" : "اختر المقاس", arabic);
            }
            foreach (var availableSize in item.Sizes)
            {
                var value = (await attributes.GetProductAttributeValuesAsync(mapping.Id)).FirstOrDefault(v => v.Name == availableSize);
                if (value == null)
                {
                    value = new ProductAttributeValue { ProductAttributeMappingId = mapping.Id, Name = availableSize,
                        AttributeValueType = AttributeValueType.Simple, Quantity = 1, DisplayOrder = item.Sizes.IndexOf(availableSize) };
                    await attributes.InsertProductAttributeValueAsync(value);
                }
                var xml = parser.AddProductAttribute("", mapping, value.Id.ToString());
                if (!(await attributes.GetAllProductAttributeCombinationsAsync(product.Id)).Any(c => c.AttributesXml == xml))
                    await attributes.InsertProductAttributeCombinationAsync(new ProductAttributeCombination { ProductId = product.Id,
                        AttributesXml = xml, StockQuantity = 10, AllowOutOfStockOrders = false, Sku = item.Sku + "-" + availableSize });
            }
        }
        if ((await products.GetProductPicturesByProductIdAsync(product.Id)).Count == 0)
        {
            var picture = await pictures.InsertPictureAsync(await File.ReadAllBytesAsync(Path.Combine(directory, item.Image)), "image/webp",
                item.Slug, item.Name + " — " + item.ArabicName, item.Name);
            ledger.Pictures.Add(picture.Id); SaveLedger();
            await products.InsertProductPictureAsync(new ProductPicture { ProductId = product.Id, PictureId = picture.Id, DisplayOrder = 0 });
        }
        ledger.Completed.Add(item.Sku); SaveLedger();
        Console.WriteLine($"Created/verified {item.Sku}");
    }
    // Native related-products mappings: two neighbours within the approved main category.
    foreach (var group in manifest.GroupBy(i => i.Code))
    {
        var items = group.ToArray();
        for (var i = 0; i < items.Length; i++)
        {
            var id = ledger.Products[items[i].Sku];
            var related = await products.GetRelatedProductsByProductId1Async(id, true);
            for (var step = 1; step <= 2; step++)
            {
                var target = ledger.Products[items[(i + step) % items.Length].Sku];
                if (!related.Any(r => r.ProductId2 == target))
                    await products.InsertRelatedProductAsync(new RelatedProduct { ProductId1 = id, ProductId2 = target, DisplayOrder = step });
            }
        }
    }
    foreach (var tag in await tags.GetAllProductTagsAsync())
    {
        var item = manifest.FirstOrDefault(i => i.Collection == tag.Name);
        var nameAr = item?.ArabicCollection ?? (tag.Name == "Gold Edition" ? "الإصدار الذهبي" : tag.Name == "Retro Collection" ? "تراث النشامى" : tag.Name);
        if (!beforeTags.Contains(tag.Id) && !ledger.Tags.Contains(tag.Id)) ledger.Tags.Add(tag.Id);
        if (ledger.Tags.Contains(tag.Id)) await localized.SaveLocalizedValueAsync(tag, t => t.Name, nameAr, arabic);
        if (item != null) await Setting($"nashmi.collection.{item.CollectionKey}.tagid", tag.Id.ToString());
        if (tag.Name == "Gold Edition") await Setting("nashmi.collection.gold.tagid", tag.Id.ToString());
    }
    foreach (var (code, category) in categoryMap)
    {
        if (category.PictureId != 0 || !ledger.Categories.Contains(category.Id)) continue;
        var first = await products.GetProductBySkuAsync(manifest.First(i => i.Code == code).Sku);
        category.PictureId = (await products.GetProductPicturesByProductIdAsync(first.Id)).First().PictureId;
        await categories.UpdateCategoryAsync(category);
    }
    await Setting("catalogsettings.newproductsenabled", "True");
    await Setting("catalogsettings.recentlyviewedproductsenabled", "True");
    await Setting("catalogsettings.enablepricerangefiltering", "True");
    await Setting("catalogsettings.enablespecificationattributefiltering", "True");
    await Setting("catalogsettings.allowproductsorting", "True");
    SaveLedger();
}

var checks = new List<object>();
void Check(string name, bool passed, object detail)
{
    checks.Add(new { Check = name, Passed = passed, Detail = detail });
    if (!passed) throw new Exception("Verification failed: " + name);
}
Check("Exactly four root categories", (await categories.GetAllCategoriesAsync(showHidden: true)).Count(c => c.ParentCategoryId == 0) == 4, 4);
Check("Exactly 60 active products", await Count("SELECT COUNT(*) FROM Product WHERE Deleted=0") == 60, 60);
Check("No duplicate SKUs", await Count("SELECT COUNT(*) FROM (SELECT Sku FROM Product WHERE Deleted=0 GROUP BY Sku HAVING COUNT(*)>1) x") == 0, 0);
var result = new List<object>();
foreach (var item in manifest)
{
    var product = await products.GetProductBySkuAsync(item.Sku) ?? throw new Exception("Missing " + item.Sku);
    Check(item.Sku + " price/publication", product.Price == item.Price && product.Published && !product.Deleted, product.Price);
    Check(item.Sku + " Arabic content", await localized.GetLocalizedValueAsync(arabic, product.Id, "Product", "Name") == item.ArabicName &&
        !string.IsNullOrWhiteSpace(await localized.GetLocalizedValueAsync(arabic, product.Id, "Product", "FullDescription")), arabic);
    var mappings = await attributes.GetProductAttributeMappingsByProductIdAsync(product.Id);
    var combinations = await attributes.GetAllProductAttributeCombinationsAsync(product.Id);
    Check(item.Sku + " stock", item.Sizes.Count > 0 ? combinations.Count == item.Sizes.Count && combinations.All(c => c.StockQuantity == 10 && !c.AllowOutOfStockOrders) && mappings.Single().IsRequired : product.StockQuantity == 10, combinations.Count);
    var pp = await products.GetProductPicturesByProductIdAsync(product.Id);
    Check(item.Sku + " image", pp.Count == 1, pp.Count);
    Check(item.Sku + " related products", (await products.GetRelatedProductsByProductId1Async(product.Id)).Count == 2, 2);
    result.Add(new { item.Sku, ProductId = product.Id, item.Name, item.ArabicName, item.Price, item.Category, item.Collection,
        Slug = await urls.GetActiveSlugAsync(product.Id, "Product", 0), PictureId = pp.Single().PictureId,
        MappingId = mappings.FirstOrDefault()?.Id, Values = mappings.Count > 0 ? (await attributes.GetProductAttributeValuesAsync(mappings[0].Id)).Select(v => new { v.Id, v.Name }).ToArray() : null });
}
foreach (var category in await categories.GetAllCategoriesAsync())
    Check(category.Name + " count", (await categories.GetProductCategoriesByCategoryIdAsync(category.Id)).TotalCount == 15, 15);
var countSummary = new Dictionary<string, int>();
foreach (var table in new[] { "Product", "Category", "ProductAttribute", "Product_ProductAttribute_Mapping", "ProductAttributeValue", "ProductAttributeCombination", "Picture", "Product_Picture_Mapping", "Product_Category_Mapping", "Product_ProductTag_Mapping", "SpecificationAttribute", "SpecificationAttributeOption", "Product_SpecificationAttribute_Mapping", "RelatedProduct", "ProductTag" })
    countSummary[table] = await Count($"SELECT COUNT(*) FROM [{table}]");
File.WriteAllText(Path.Combine(root, "Verification", "Phase2B", "catalog-records.json"), JsonSerializer.Serialize(result, options));
File.WriteAllText(Path.Combine(root, "Verification", "Phase2B", mode + "-counts.json"), JsonSerializer.Serialize(countSummary, options));
File.WriteAllText(Path.Combine(root, "Verification", "Phase2B", "service-checks.json"), JsonSerializer.Serialize(checks, options));
Console.WriteLine($"PASS: {checks.Count} native service checks. Mode: {mode}. Counts: " + JsonSerializer.Serialize(countSummary));

class Ledger
{
    public Dictionary<string, int> Products { get; set; } = [];
    public HashSet<string> Completed { get; set; } = [];
    public List<int> Categories { get; set; } = [];
    public List<int> Attributes { get; set; } = [];
    public List<int> Specifications { get; set; } = [];
    public List<int> Pictures { get; set; } = [];
    public List<int> Tags { get; set; } = [];
    public Dictionary<string, string?> Settings { get; set; } = [];
    public bool RolledBack { get; set; }
}
class CatalogEngine : NopEngine
{
    public void Bind(IServiceProvider provider) => ServiceProvider = provider;
}
class Item
{
    public string Sku { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string ArabicName { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
    public string ArabicCategory { get; set; } = "";
    public string CollectionKey { get; set; } = "";
    public string Collection { get; set; } = "";
    public string ArabicCollection { get; set; } = "";
    public string Color { get; set; } = "";
    public string ArabicColor { get; set; } = "";
    public List<string> Sizes { get; set; } = [];
    public string ShortDescription { get; set; } = "";
    public string ArabicShortDescription { get; set; } = "";
    public string FullDescription { get; set; } = "";
    public string ArabicFullDescription { get; set; } = "";
    public string Image { get; set; } = "";
    public string ImageLimitation { get; set; } = "";
    public string Slug { get; set; } = "";
    public bool Featured { get; set; }
    public bool IsNew { get; set; }
    public bool Gold { get; set; }
    public bool Retro { get; set; }
}
