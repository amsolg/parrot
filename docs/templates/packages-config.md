# Configuration des Packages NuGet pour Parrot

## Packages Requis pour le Projet Principal (Parrot.Core)

### Logging
```xml
<PackageReference Include="Serilog" Version="3.0.1" />
<PackageReference Include="Serilog.Sinks.Console" Version="4.1.0" />
<PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
<PackageReference Include="Serilog.Sinks.EventLog" Version="3.1.0" />
<PackageReference Include="Serilog.Enrichers.Thread" Version="3.1.0" />
<PackageReference Include="Serilog.Enrichers.Process" Version="2.0.2" />
```

### UWP et WinRT
```xml
<PackageReference Include="Microsoft.WindowsAPICodePack-Core" Version="1.1.4" />
<PackageReference Include="Microsoft.WindowsAPICodePack-Shell" Version="1.1.4" />
```

## Packages Requis pour les Tests (Parrot.Tests)

### Framework de Tests
```xml
<PackageReference Include="MSTest.TestFramework" Version="3.1.1" />
<PackageReference Include="MSTest.TestAdapter" Version="3.1.1" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.7.1" />
```

### Mocking
```xml
<PackageReference Include="Moq" Version="4.20.69" />
```

### Coverage de Code
```xml
<PackageReference Include="coverlet.collector" Version="6.0.0" />
<PackageReference Include="coverlet.msbuild" Version="6.0.0" />
```

## Configuration des Projets

### Parrot.Core.csproj (Exemple)
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0-windows10.0.19041.0</TargetFramework>
    <UseWinUI>true</UseWinUI>
    <OutputType>WinExe</OutputType>
    <Nullable>enable</Nullable>
    <WarningsAsErrors />
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Serilog" Version="3.0.1" />
    <PackageReference Include="Serilog.Sinks.Console" Version="4.1.0" />
    <PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
    <PackageReference Include="Serilog.Sinks.EventLog" Version="3.1.0" />
    <PackageReference Include="Serilog.Enrichers.Thread" Version="3.1.0" />
    <PackageReference Include="Serilog.Enrichers.Process" Version="2.0.2" />
  </ItemGroup>
</Project>
```

### Parrot.Tests.csproj (Exemple)
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0-windows10.0.19041.0</TargetFramework>
    <IsPackable>false</IsPackable>
    <Nullable>enable</Nullable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="MSTest.TestFramework" Version="3.1.1" />
    <PackageReference Include="MSTest.TestAdapter" Version="3.1.1" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.7.1" />
    <PackageReference Include="Moq" Version="4.20.69" />
    <PackageReference Include="coverlet.collector" Version="6.0.0" />
    <PackageReference Include="coverlet.msbuild" Version="6.0.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\src\Parrot.Core\Parrot.Core.csproj" />
  </ItemGroup>
</Project>
```

## Commandes Utiles

### Installation des Packages
```bash
# Dans le dossier du projet Core
dotnet add package Serilog
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
dotnet add package Serilog.Sinks.EventLog
dotnet add package Serilog.Enrichers.Thread
dotnet add package Serilog.Enrichers.Process

# Dans le dossier du projet Tests
dotnet add package MSTest.TestFramework
dotnet add package MSTest.TestAdapter
dotnet add package Microsoft.NET.Test.Sdk
dotnet add package Moq
dotnet add package coverlet.collector
dotnet add package coverlet.msbuild
```

### Exécution des Tests avec Coverage
```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory:TestResults
```

### Build et Test
```bash
dotnet build
dotnet test
```

## Remarques Importantes

1. **Version Windows**: Le projet cible Windows 10 version 19041 minimum pour supporter les API UserNotificationListener
2. **Nullable**: Les références nullables sont activées pour une meilleure sécurité de type
3. **Warnings as Errors**: Configuration stricte pour maintenir la qualité du code
4. **Coverage**: Configuration pour mesurer la couverture de code et atteindre l'objectif de >90%