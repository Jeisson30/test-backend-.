# RealEstate Backend (.NET 8 + MongoDB)

## Pasos para ejecutar

1. Clonar o descomprimir proyecto en Visual Studio 2022.
2. Revisar `appsettings.json` y ajustar `MongoSettings.ConnectionString` si es necesario.
3. Levantar MongoDB:
   - Local: instalar MongoDB y correr en puerto 27017.
   - Docker: `docker-compose up -d`
4. Importar datos de ejemplo:
   ```bash
   mongoimport --uri="mongodb://localhost:27017/RealEstateDb" --collection=properties --file=properties_seed.json --jsonArray
   ```
5. Ejecutar proyecto `RealEstate.Api`.
6. Abrir navegador en `https://localhost:{puerto}/swagger`.

## Tecnologías
- .NET 8
- MongoDB
- NUnit (tests)
- Swagger
