#!/bin/bash

# 1. Crear la solución principal
dotnet new sln -n KnowledgeAssistant

# 2. Crear los 4 proyectos de la Clean Architecture
dotnet new classlib -n KnowledgeAssistant.Domain -f net8.0
dotnet new classlib -n KnowledgeAssistant.Application -f net8.0
dotnet new classlib -n KnowledgeAssistant.Infrastructure -f net8.0
dotnet new webapi -n KnowledgeAssistant.API -f net8.0

# 3. Agregar los proyectos a la solución
dotnet sln KnowledgeAssistant.sln add \
    KnowledgeAssistant.Domain/KnowledgeAssistant.Domain.csproj \
    KnowledgeAssistant.Application/KnowledgeAssistant.Application.csproj \
    KnowledgeAssistant.Infrastructure/KnowledgeAssistant.Infrastructure.csproj \
    KnowledgeAssistant.API/KnowledgeAssistant.API.csproj

# 4. Establecer las referencias entre capas (Desacoplamiento)
# Application depende solo de Domain
dotnet add KnowledgeAssistant.Application/KnowledgeAssistant.Application.csproj reference KnowledgeAssistant.Domain/KnowledgeAssistant.Domain.csproj

# Infrastructure depende de Application y Domain
dotnet add KnowledgeAssistant.Infrastructure/KnowledgeAssistant.Infrastructure.csproj reference KnowledgeAssistant.Application/KnowledgeAssistant.Application.csproj

# API (Presentación) depende de Infrastructure y Application
dotnet add KnowledgeAssistant.API/KnowledgeAssistant.API.csproj reference KnowledgeAssistant.Infrastructure/KnowledgeAssistant.Infrastructure.csproj

echo "¡Estructura de Clean Architecture creada con éxito!"
