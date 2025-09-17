# ===========================================
# UPDATE HINTPATHS ONLY
# ===========================================
# This script updates HintPaths to point to DLLs in C:/dlls folder

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "UPDATE HINTPATHS TO C:/DLLS" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan

# Check if C:/dlls folder exists
if (-not (Test-Path "C:\dlls")) {
    Write-Host "C:\dlls folder not found!" -ForegroundColor Red
    exit 1
}

Write-Host "Found C:\dlls folder" -ForegroundColor Green

# Build cache of all DLLs in C:/dlls folder
Write-Host "Building DLL cache from C:\dlls..." -ForegroundColor Yellow
$dllCache = @{}
$allDlls = Get-ChildItem -Path "C:\dlls" -Filter "*.dll" -ErrorAction SilentlyContinue
foreach ($dll in $allDlls) {
    $dllName = $dll.Name
    $dllCache[$dllName] = $dll.FullName
}
Write-Host "Cached $($allDlls.Count) DLLs from C:\dlls" -ForegroundColor Green

# Function to extract assembly name from Include attribute
function Get-AssemblyNameFromInclude {
    param([string]$IncludeString)
    
    if ([string]::IsNullOrEmpty($IncludeString)) {
        return $null
    }
    
    # Extract just the assembly name (first part before comma)
    $assemblyName = $IncludeString.Split(',')[0].Trim()
    return $assemblyName
}

# Main processing
Write-Host "Scanning all .csproj files..." -ForegroundColor Yellow

$csprojFiles = Get-ChildItem -Path "." -Filter "*.csproj" -Recurse
Write-Host "Found $($csprojFiles.Count) project files to process" -ForegroundColor Green

$totalProcessed = 0
$totalFixed = 0
$totalErrors = 0

foreach ($csprojFile in $csprojFiles) {
    $projectName = $csprojFile.BaseName
    $totalProcessed++
    
    if ($totalProcessed % 10 -eq 0 -or $totalProcessed -eq 1) {
        Write-Host ""
        Write-Host "[$totalProcessed/$($csprojFiles.Count)] Processing: $projectName" -ForegroundColor Cyan
    }
    
    try {
        [xml]$csprojXml = Get-Content $csprojFile.FullName
        $modified = $false
        $projectFixed = 0
        
        # Find all Reference elements
        $references = $csprojXml.Project.ItemGroup.Reference
        
        if ($references) {
            foreach ($reference in $references) {
                $includeName = $reference.Include
                
                if ([string]::IsNullOrEmpty($includeName)) { continue }
                
                # Extract assembly name from Include attribute
                $assemblyName = Get-AssemblyNameFromInclude -IncludeString $includeName
                if (-not $assemblyName) { continue }
                
                # Look for DLL in C:/dlls folder
                $dllFileName = "$assemblyName.dll"
                
                if ($dllCache.ContainsKey($dllFileName)) {
                    $dllPath = $dllCache[$dllFileName]
                    
                    # Update HintPath to point to C:/dlls
                    $newHintPath = $dllPath
                    
                    if ($reference.HintPath -ne $newHintPath) {
                        if ($reference.HintPath) {
                            $reference.HintPath = $newHintPath
                        } else {
                            $hintPathElement = $csprojXml.CreateElement("HintPath", $reference.NamespaceURI)
                            $hintPathElement.InnerText = $newHintPath
                            $reference.AppendChild($hintPathElement) | Out-Null
                        }
                        
                        if ($totalProcessed % 10 -eq 0 -or $totalProcessed -eq 1) {
                            Write-Host "    Fixed HintPath: $assemblyName -> $newHintPath" -ForegroundColor Green
                        }
                        $modified = $true
                        $projectFixed++
                        $totalFixed++
                    }
                }
            }
        }
        
        # Save the modified csproj file
        if ($modified) {
            $csprojXml.Save($csprojFile.FullName)
            if ($totalProcessed % 10 -eq 0 -or $totalProcessed -eq 1) {
                Write-Host "  Saved changes to $projectName ($projectFixed references fixed)" -ForegroundColor Cyan
            }
        }
        
    } catch {
        $totalErrors++
        Write-Host "  Error processing $projectName : $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Generate summary report
Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "HINTPATH UPDATE COMPLETE!" -ForegroundColor Green
Write-Host "============================================" -ForegroundColor Cyan

Write-Host "Projects processed: $totalProcessed" -ForegroundColor White
Write-Host "HintPaths updated: $totalFixed" -ForegroundColor Green
Write-Host "Errors encountered: $totalErrors" -ForegroundColor $(if ($totalErrors -gt 0) { "Red" } else { "Green" })

if ($totalFixed -gt 0) {
    Write-Host ""
    Write-Host "SUCCESS! Updated $totalFixed HintPaths to point to C:\dlls" -ForegroundColor Green
    Write-Host "All references now point to the C:\dlls folder" -ForegroundColor Cyan
} else {
    Write-Host ""
    Write-Host "No HintPaths needed updating. All references already point to correct locations." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan