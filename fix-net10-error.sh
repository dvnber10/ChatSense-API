#!/bin/bash

echo "🔧 Solucionando NETSDK1226 en .NET 10..."

# Agregar AllowMissingPrunePackageData a todos los .csproj
find . -name "*.csproj" -type f | while read file; do
    echo "  Corrigiendo: $file"
    
    # Primero, asegurarnos de que tiene PropertyGroup
    if grep -q "<PropertyGroup>" "$file"; then
        # Agregar la propiedad si no existe
        if ! grep -q "AllowMissingPrunePackageData" "$file"; then
            # Insertar después del primer PropertyGroup
            sed -i '0,/<PropertyGroup>/s/<PropertyGroup>/<PropertyGroup>\n    <AllowMissingPrunePackageData>true<\/AllowMissingPrunePackageData>/' "$file"
        fi
    else
        # Si no tiene PropertyGroup, crear uno
        sed -i 's/<Project.*>/&\n  <PropertyGroup>\n    <AllowMissingPrunePackageData>true<\/AllowMissingPrunePackageData>\n  <\/PropertyGroup>/' "$file"
    fi
done

echo "✅ ¡Corregido!"
