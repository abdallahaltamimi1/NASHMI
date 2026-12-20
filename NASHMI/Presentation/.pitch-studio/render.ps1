param($Deck='pitch.pptx')
$ErrorActionPreference='Stop'
$pp=New-Object -ComObject PowerPoint.Application
$slides=$pp.Presentations.Open((Resolve-Path "$PSScriptRoot/$Deck").Path,-1,0,0)
try {
foreach ($slide in $slides.Slides) {
 $slide.Export("$PSScriptRoot/view$($slide.SlideIndex).png","PNG",1440,810)
 Write-Output "$($slide.SlideIndex) $($slide.Shapes.Count) shapes"
}
} finally { $slides.Close() }
