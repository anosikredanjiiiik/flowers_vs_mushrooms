$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$ms="$env:windir\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"
if(!(Test-Path $ms)){$ms="$env:windir\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe"}
$ref="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
if(!(Test-Path "$ref\mscorlib.dll")){
 $ref="$PSScriptRoot\.packages\build\.NETFramework\v4.8"
 if(!(Test-Path "$ref\mscorlib.dll")){
 New-Item -ItemType Directory -Force .packages | Out-Null
 Invoke-WebRequest 'https://api.nuget.org/v3-flatcontainer/microsoft.netframework.referenceassemblies.net48/1.0.3/microsoft.netframework.referenceassemblies.net48.1.0.3.nupkg' -OutFile .packages\ref.zip -UseBasicParsing
 Expand-Archive .packages\ref.zip .packages -Force
 }
}
& $ms FlowersVsMushrooms.sln /t:Rebuild /p:Configuration=Release "/p:FrameworkPathOverride=$ref" "/p:TargetFrameworkRootPath=$ref\..\.." /verbosity:normal
if($LASTEXITCODE){throw 'Build failed'}
& .\Tests\bin\Release\FlowersVsMushrooms.Tests.exe
if($LASTEXITCODE){throw 'Tests failed'}
New-Item -ItemType Directory -Force dist | Out-Null
Copy-Item WinForms\bin\Release\*.exe,WinForms\bin\Release\*.dll,Assets,Examples dist -Force -Recurse

