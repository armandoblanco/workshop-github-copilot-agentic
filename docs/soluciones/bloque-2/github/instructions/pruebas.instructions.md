---
applyTo: "src/Contoso.Maintenance.Api.Tests/**/*.cs"
---

# Convenciones de pruebas

- Usa xUnit. `[Fact]` para un caso y `[Theory]` con `[InlineData]` para casos tabulares.
- Nombra cada prueba como `Metodo_Escenario_ResultadoEsperado`.
- Separa Arrange, Act y Assert con una línea en blanco. No escribas comentarios `// Arrange`.
- Crea el servicio con `TestFactory.CreateService()`. Nunca uses `TimeProvider.System`.
- Cada prueba verifica un solo comportamiento.
