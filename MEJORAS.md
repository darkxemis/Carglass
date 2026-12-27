# Código mejorable / observaciones

He mantenido la arquitectura por capas que ya traía el esqueleto (Api, BL, DL, Dtos y Entities) y no he añadido piezas que el enunciado no pidiera. Aquí dejo lo que ya está corregido y lo que dejaría para una siguiente vuelta.

## Cosas corregidas

- `ClientAppService` dependía de la clase concreta del repositorio. Ahora depende de `ICrudRepository<T>`, y los repositorios se registran por convención en `DL/Module.cs`.
- Los nombres de `ClientAppService` se han renombrado para que se entiendan.
- Los validadores se registran por convención en `Dtos/Module.cs`, igual que los `AppService` en BL. Añadir un validador nuevo no obliga a tocar el módulo.
- El CRUD de clientes comprueba que no se repita el Id ni el DocNum y valida el formato del NIF cuando el tipo es `nif`.
- Se ha añadido el CRUD de productos (entidad, repositorio, DTO, validador, servicio y controller) y el endpoint `KeepAlive` de HealthCheck.
- Los errores de negocio lanzan `AppException` con un código traducible y un middleware común los convierte en respuestas HTTP. Los códigos están centralizados en `ErrorCodes`.
- Los repositorios en memoria son singleton y usan `lock`, para que el estado se mantenga entre peticiones.
- Las operaciones de repositorio y servicios son asíncronas y aceptan `CancellationToken`, para no bloquear hilos si el repositorio pasa a ser una base de datos o una llamada HTTP.
- La documentación XML de los comentarios está activada para que Swagger muestre las descripciones.
- Hay tests unitarios de validadores, repositorios y servicios, y tests de integración de la API.

## Mejoras que dejaría para más adelante

1. **DTOs como `record`.** `ClientDto` y `ProductDto` son clases mutables porque es lo que mejor encaja con el model binding de ASP.NET Core, la deserialización con `System.Text.Json` y FluentValidation. En una siguiente iteración se podrían pasar a `record` con propiedades `init`: dan igualdad por valor, evitan cambios accidentales y ahorran boilerplate. Habría que revisar cómo quedan el binding, Swagger y los tests, pero el contrato JSON sería el mismo.

2. **Entidades anémicas.** `Client` y `Product` solo tienen propiedades. En `Client`, `DocType` es un string y el formato del NIF se valida fuera de la entidad. Con un dominio más grande usaría un enum o un value object para el documento.

3. **Validación de duplicados no atómica.** `Create` comprueba si existe el Id (y el DocNum en clientes) y después inserta. El `lock` del repositorio protege cada operación por separado, no la secuencia completa, así que con concurrencia real podría colarse un duplicado. En una base de datos esto se reforzaría con restricciones `UNIQUE`.

4. **Interfaces CRUD genéricas.** `ICrudRepository<T>` e `ICrudAppService<TDto>` están bien para esta prueba, pero con más entidades usaría interfaces más específicas (`IClientRepository`, `IProductRepository`) y métodos con nombre de negocio.

5. **Validadores en Dtos.** Las reglas de formato encajan ahí, pero las reglas de negocio como la del NIF podrían vivir en BL o en el dominio (la de duplicados ya está en los servicios de BL). Además, como `ClientDto` y `Client` tienen las mismas propiedades, AutoMapper apenas hace nada; se podría quitar o sustituir por métodos de conversión explícitos.

6. **Endpoints solo con body.** `PUT` y `DELETE` reciben el DTO en el body, tal y como venía en el esqueleto. Mantendría las rutas originales por compatibilidad, pero añadiría también `PUT /clients/{id}`, `DELETE /clients/{id}`, `PUT /products/{id}` y `DELETE /products/{id}`, que son más cómodas y encajan mejor con REST.

7. **Paginación y filtrado.** `GetAll` devuelve todos los registros sin filtros. Si el volumen crece habría que paginar y permitir filtrar por campos concretos.

8. **CORS.** No está configurado. No hace falta para Swagger ni Postman, pero si un frontend en otro origen va a llamar a la API habría que añadir una política con los orígenes permitidos en `appsettings.json` (nunca `AllowAnyOrigin()` en producción).

9. **Autenticación y autorización.** La API está abierta. Para un entorno real faltaría proteger los endpoints (por ejemplo con JWT) y limitar quién puede crear, modificar o borrar.

10. **HealthCheck con rutas duplicadas.** El controller responde en `/healthcheck` y en `/healthcheck/keepalive`. Está hecho así para que funcione tanto si el monitor llama a la raíz como si llama al endpoint con nombre, pero en un proyecto real dejaría solo una de las dos.

11. **Logging.** Hay logs de peticiones con Serilog, pero en producción los enviaría a un sink central (Seq, Elastic, etc.) y cuidaría que no se registren datos personales de clientes.

12. **Paquetes y framework.** El proyecto está en `net6.0`, que ya no tiene soporte, y AutoMapper `12.0.1` muestra avisos de seguridad en NuGet. En un proyecto real actualizaría el framework y las dependencias. Si se sube a .NET 10 también valoraría usar el generador OpenAPI integrado en lugar de Swashbuckle.

13. **Tests.** La cobertura es buena para lo que pide la prueba, pero se podrían añadir tests de concurrencia sobre los repositorios en memoria, tests de más casos límite de validación y tests de carga de configuración.

14. **Igualdad de entidades.** `Client` y `Product` no implementan `Equals` ni `GetHashCode`. Ahora mismo no hace falta porque los repositorios usan `Dictionary<int, T>` y localizan por Id, pero si se usaran `List` o `HashSet` directamente habría que implementarla o mantener el diccionario.
