using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Data;

public sealed class NutriPlanDbContext(DbContextOptions<NutriPlanDbContext> options)
    : IdentityUserContext<Usuario>(options)
{
    public DbSet<PerfilUsuario> PerfilesUsuarios => Set<PerfilUsuario>();

    public DbSet<Alimento> Alimentos => Set<Alimento>();

    public DbSet<Receta> Recetas => Set<Receta>();

    public DbSet<RecetaIngrediente> RecetaIngredientes => Set<RecetaIngrediente>();

    public DbSet<PreferenciaAlimentaria> PreferenciasAlimentarias =>
        Set<PreferenciaAlimentaria>();

    public DbSet<UsuarioPreferenciaAlimentaria> UsuariosPreferenciasAlimentarias =>
        Set<UsuarioPreferenciaAlimentaria>();

    public DbSet<UsuarioAlimentoExcluido> UsuariosAlimentosExcluidos =>
        Set<UsuarioAlimentoExcluido>();

    public DbSet<PreferenciaAlimento> PreferenciasAlimentos =>
        Set<PreferenciaAlimento>();

    public DbSet<UsuarioPreferenciaAlimento> UsuariosPreferenciasAlimentos =>
        Set<UsuarioPreferenciaAlimento>();

    public DbSet<AlimentoPreferenciaAlimento> AlimentosPreferenciasAlimentos =>
        Set<AlimentoPreferenciaAlimento>();

    public DbSet<RecetaRestriccionAlimentaria> RecetasRestriccionesAlimentarias =>
        Set<RecetaRestriccionAlimentaria>();

    public DbSet<InformacionNutricionalReceta> InformacionNutricionalRecetas =>
        Set<InformacionNutricionalReceta>();

    public DbSet<MenuSemanal> MenusSemanales => Set<MenuSemanal>();

    public DbSet<MenuComida> MenuComidas => Set<MenuComida>();

    public DbSet<ListaCompra> ListasCompras => Set<ListaCompra>();

    public DbSet<ItemListaCompra> ItemsListasCompras => Set<ItemListaCompra>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PerfilUsuario>(entity =>
        {
            entity.ToTable("PerfilesUsuarios");

            entity.HasKey(perfil => perfil.UsuarioId);

            entity.Property(perfil => perfil.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(perfil => perfil.PresupuestoDiario)
                .HasPrecision(10, 2)
                .IsRequired(false);

            entity.Property(perfil => perfil.OnboardingCompletado)
                .HasDefaultValue(false)
                .IsRequired();

            entity.Property(perfil => perfil.FotoPerfil)
                .HasColumnType("mediumblob")
                .IsRequired(false);

            entity.Property(perfil => perfil.FotoPerfilTipoContenido)
                .HasMaxLength(50)
                .IsRequired(false);

            entity.Property(perfil => perfil.FotoPerfilActualizadaEnUtc)
                .IsRequired(false);

            entity.HasOne(perfil => perfil.Usuario)
                .WithOne(usuario => usuario.Perfil)
                .HasForeignKey<PerfilUsuario>(perfil => perfil.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Alimento>(entity =>
        {
            entity.ToTable("Alimentos");

            entity.HasKey(alimento => alimento.Id);

            entity.Property(alimento => alimento.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(alimento => alimento.Nombre)
                .IsUnique();
        });

        modelBuilder.Entity<Receta>(entity =>
        {
            entity.ToTable("Recetas");

            entity.HasKey(receta => receta.Id);

            entity.Property(receta => receta.Nombre)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(receta => receta.Descripcion)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(receta => receta.Instrucciones)
                .HasColumnType("longtext")
                .IsRequired();

            entity.Property(receta => receta.Porciones)
                .IsRequired();

            entity.Property(receta => receta.CostoEstimado)
                .HasPrecision(10, 2);

            entity.Property(receta => receta.TipoComida)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(receta => receta.TipoComida);
        });

        modelBuilder.Entity<RecetaIngrediente>(entity =>
        {
            entity.ToTable("RecetaIngredientes");

            entity.HasKey(ingrediente => new
            {
                ingrediente.RecetaId,
                ingrediente.AlimentoId
            });

            entity.Property(ingrediente => ingrediente.Cantidad)
                .HasPrecision(10, 3)
                .IsRequired();

            entity.Property(ingrediente => ingrediente.UnidadMedida)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(ingrediente => ingrediente.EstadoPreparacion)
                .HasMaxLength(50);

            entity.HasOne(ingrediente => ingrediente.Receta)
                .WithMany(receta => receta.Ingredientes)
                .HasForeignKey(ingrediente => ingrediente.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ingrediente => ingrediente.Alimento)
                .WithMany(alimento => alimento.RecetaIngredientes)
                .HasForeignKey(ingrediente => ingrediente.AlimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(ingrediente => ingrediente.AlimentoId);
        });

        modelBuilder.Entity<PreferenciaAlimentaria>(entity =>
        {
            entity.ToTable("PreferenciasAlimentarias");

            entity.HasKey(preferencia => preferencia.Id);

            entity.Property(preferencia => preferencia.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(preferencia => preferencia.Descripcion)
                .HasMaxLength(250);

            entity.HasIndex(preferencia => preferencia.Nombre)
                .IsUnique();

            entity.HasData(
                new PreferenciaAlimentaria
                {
                    Id = 1,
                    Nombre = "Vegetariana",
                    Descripcion = "Evita carnes y pescados."
                },
                new PreferenciaAlimentaria
                {
                    Id = 2,
                    Nombre = "Vegana",
                    Descripcion = "Evita productos de origen animal."
                },
                new PreferenciaAlimentaria
                {
                    Id = 3,
                    Nombre = "Sin gluten",
                    Descripcion = "Evita alimentos que contienen gluten."
                },
                new PreferenciaAlimentaria
                {
                    Id = 4,
                    Nombre = "Sin lactosa",
                    Descripcion = "Evita alimentos que contienen lactosa."
                },
                new PreferenciaAlimentaria
                {
                    Id = 5,
                    Nombre = "Alta en proteínas",
                    Descripcion = "Prioriza alimentos con mayor aporte proteico."
                });
        });

        modelBuilder.Entity<UsuarioPreferenciaAlimentaria>(entity =>
        {
            entity.ToTable("UsuariosPreferenciasAlimentarias");

            entity.HasKey(relacion => new
            {
                relacion.UsuarioId,
                relacion.PreferenciaAlimentariaId
            });

            entity.HasOne(relacion => relacion.Usuario)
                .WithMany(usuario => usuario.PreferenciasAlimentarias)
                .HasForeignKey(relacion => relacion.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(relacion => relacion.PreferenciaAlimentaria)
                .WithMany(preferencia => preferencia.Usuarios)
                .HasForeignKey(relacion => relacion.PreferenciaAlimentariaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UsuarioAlimentoExcluido>(entity =>
        {
            entity.ToTable("UsuariosAlimentosExcluidos");

            entity.HasKey(relacion => new
            {
                relacion.UsuarioId,
                relacion.AlimentoId
            });

            entity.HasOne(relacion => relacion.Usuario)
                .WithMany(usuario => usuario.AlimentosExcluidos)
                .HasForeignKey(relacion => relacion.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(relacion => relacion.Alimento)
                .WithMany(alimento => alimento.UsuariosExcluyentes)
                .HasForeignKey(relacion => relacion.AlimentoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PreferenciaAlimento>(entity =>
        {
            entity.ToTable("PreferenciasAlimentos");

            entity.HasKey(preferencia => preferencia.Id);

            entity.Property(preferencia => preferencia.Nombre)
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_ai_ci")
                .IsRequired();

            entity.HasIndex(preferencia => preferencia.Nombre)
                .IsUnique();
        });

        modelBuilder.Entity<UsuarioPreferenciaAlimento>(entity =>
        {
            entity.ToTable("UsuariosPreferenciasAlimentos");

            entity.HasKey(relacion => new
            {
                relacion.UsuarioId,
                relacion.PreferenciaAlimentoId
            });

            entity.HasOne(relacion => relacion.Usuario)
                .WithMany(usuario => usuario.PreferenciasAlimentos)
                .HasForeignKey(relacion => relacion.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(relacion => relacion.PreferenciaAlimento)
                .WithMany(preferencia => preferencia.Usuarios)
                .HasForeignKey(relacion => relacion.PreferenciaAlimentoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AlimentoPreferenciaAlimento>(entity =>
        {
            entity.ToTable("AlimentosPreferenciasAlimentos");

            entity.HasKey(relacion => new
            {
                relacion.AlimentoId,
                relacion.PreferenciaAlimentoId
            });

            entity.HasOne(relacion => relacion.Alimento)
                .WithMany(alimento => alimento.Preferencias)
                .HasForeignKey(relacion => relacion.AlimentoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(relacion => relacion.PreferenciaAlimento)
                .WithMany(preferencia => preferencia.Alimentos)
                .HasForeignKey(relacion => relacion.PreferenciaAlimentoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RecetaRestriccionAlimentaria>(entity =>
        {
            entity.ToTable("RecetasRestriccionesAlimentarias");

            entity.HasKey(relacion => new
            {
                relacion.RecetaId,
                relacion.PreferenciaAlimentariaId
            });

            entity.Property(relacion => relacion.Estado)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(relacion => relacion.FuenteVerificacion)
                .HasMaxLength(250);

            entity.Property(relacion => relacion.Observacion)
                .HasMaxLength(500);

            entity.HasOne(relacion => relacion.Receta)
                .WithMany(receta => receta.RestriccionesAlimentarias)
                .HasForeignKey(relacion => relacion.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(relacion => relacion.PreferenciaAlimentaria)
                .WithMany(preferencia => preferencia.Recetas)
                .HasForeignKey(relacion => relacion.PreferenciaAlimentariaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InformacionNutricionalReceta>(entity =>
        {
            entity.ToTable("InformacionNutricionalRecetas");

            entity.HasKey(informacion => informacion.RecetaId);

            entity.Property(informacion => informacion.ProteinaGramosPorPorcion)
                .HasPrecision(10, 3);

            entity.Property(informacion => informacion.CaloriasPorPorcion)
                .HasPrecision(10, 3);

            entity.Property(informacion => informacion.CarbohidratosGramosPorPorcion)
                .HasPrecision(10, 3);

            entity.Property(informacion => informacion.GrasasGramosPorPorcion)
                .HasPrecision(10, 3);

            entity.Property(informacion => informacion.EstadoVerificacion)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(informacion => informacion.FuenteVerificacion)
                .HasMaxLength(250);

            entity.Property(informacion => informacion.Observacion)
                .HasMaxLength(500);

            entity.HasOne(informacion => informacion.Receta)
                .WithOne(receta => receta.InformacionNutricional)
                .HasForeignKey<InformacionNutricionalReceta>(
                    informacion => informacion.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MenuSemanal>(entity =>
        {
            entity.ToTable("MenusSemanales");

            entity.HasKey(menu => menu.Id);

            entity.Property(menu => menu.FechaInicio)
                .HasConversion(
                    fecha => fecha.ToDateTime(TimeOnly.MinValue),
                    fecha => DateOnly.FromDateTime(fecha))
                .HasColumnType("date")
                .IsRequired();

            entity.Property(menu => menu.FechaFin)
                .HasConversion(
                    fecha => fecha.ToDateTime(TimeOnly.MinValue),
                    fecha => DateOnly.FromDateTime(fecha))
                .HasColumnType("date")
                .IsRequired();

            entity.Property(menu => menu.Estado)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(menu => menu.EsActual);

            entity.Property(menu => menu.PresupuestoDiarioAplicado)
                .HasPrecision(10, 2)
                .IsRequired();

            entity.Property(menu => menu.AlgoritmoVersion)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(menu => menu.Version)
                .IsConcurrencyToken()
                .IsRequired();

            entity.HasIndex(menu => new
            {
                menu.UsuarioId,
                menu.EsActual
            })
            .IsUnique();

            entity.HasIndex(menu => new
            {
                menu.UsuarioId,
                menu.FechaInicio,
                menu.GeneradoEnUtc
            });

            entity.HasOne(menu => menu.Usuario)
                .WithMany(usuario => usuario.MenusSemanales)
                .HasForeignKey(menu => menu.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MenuComida>(entity =>
        {
            entity.ToTable("MenuComidas");

            entity.HasKey(comida => comida.Id);

            entity.Property(comida => comida.Fecha)
                .HasConversion(
                    fecha => fecha.ToDateTime(TimeOnly.MinValue),
                    fecha => DateOnly.FromDateTime(fecha))
                .HasColumnType("date")
                .IsRequired();

            entity.Property(comida => comida.TipoComida)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(comida => comida.Estado)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(comida => comida.MotivoNoAsignacion)
                .HasMaxLength(100);

            entity.Property(comida => comida.NombreRecetaSnapshot)
                .HasMaxLength(150);

            entity.Property(comida => comida.CostoPorPorcionSnapshot)
                .HasPrecision(10, 4);

            entity.Property(comida => comida.PuntajeSeleccion)
                .HasPrecision(10, 4);

            entity.HasIndex(comida => new
            {
                comida.MenuSemanalId,
                comida.Fecha,
                comida.TipoComida
            })
            .IsUnique();

            entity.HasOne(comida => comida.MenuSemanal)
                .WithMany(menu => menu.Comidas)
                .HasForeignKey(comida => comida.MenuSemanalId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(comida => comida.Receta)
                .WithMany(receta => receta.MenusComidas)
                .HasForeignKey(comida => comida.RecetaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ListaCompra>(entity =>
        {
            entity.ToTable("ListasCompras");

            entity.HasKey(lista => lista.Id);

            entity.Property(lista => lista.VersionMenuGenerada)
                .IsRequired();

            entity.Property(lista => lista.EsParcial)
                .IsRequired();

            entity.Property(lista => lista.Version)
                .IsConcurrencyToken()
                .IsRequired();

            entity.HasIndex(lista => lista.MenuSemanalId)
                .IsUnique();

            entity.HasOne(lista => lista.MenuSemanal)
                .WithOne(menu => menu.ListaCompra)
                .HasForeignKey<ListaCompra>(lista => lista.MenuSemanalId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemListaCompra>(entity =>
        {
            entity.ToTable("ItemsListasCompras");

            entity.HasKey(item => item.Id);

            entity.Property(item => item.NombreAlimentoSnapshot)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(item => item.Cantidad)
                .HasPrecision(12, 3)
                .IsRequired();

            entity.Property(item => item.UnidadMedida)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(item => item.Estado)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(item => item.Version)
                .IsConcurrencyToken()
                .IsRequired();

            entity.HasIndex(item => new
            {
                item.ListaCompraId,
                item.AlimentoId,
                item.UnidadMedida
            })
            .IsUnique();

            entity.HasIndex(item => item.AlimentoId);

            entity.HasOne(item => item.ListaCompra)
                .WithMany(lista => lista.Items)
                .HasForeignKey(item => item.ListaCompraId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Alimento)
                .WithMany(alimento => alimento.ItemsListasCompras)
                .HasForeignKey(item => item.AlimentoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedPreferenciasAlimentos(modelBuilder);
        SeedCatalogo(modelBuilder);
        SeedVerificacionRecetas(modelBuilder);
    }

    private static void SeedPreferenciasAlimentos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PreferenciaAlimento>().HasData(
            new PreferenciaAlimento { Id = 1, Nombre = "Pollo" },
            new PreferenciaAlimento { Id = 2, Nombre = "Verduras" },
            new PreferenciaAlimento { Id = 3, Nombre = "Carnes" },
            new PreferenciaAlimento { Id = 4, Nombre = "Pescado" },
            new PreferenciaAlimento { Id = 5, Nombre = "Frutas" },
            new PreferenciaAlimento { Id = 6, Nombre = "Legumbres" });

        modelBuilder.Entity<AlimentoPreferenciaAlimento>().HasData(
            new AlimentoPreferenciaAlimento
            {
                AlimentoId = 7,
                PreferenciaAlimentoId = 1
            },
            new AlimentoPreferenciaAlimento
            {
                AlimentoId = 5,
                PreferenciaAlimentoId = 2
            },
            new AlimentoPreferenciaAlimento
            {
                AlimentoId = 6,
                PreferenciaAlimentoId = 2
            },
            new AlimentoPreferenciaAlimento
            {
                AlimentoId = 9,
                PreferenciaAlimentoId = 2
            },
            new AlimentoPreferenciaAlimento
            {
                AlimentoId = 3,
                PreferenciaAlimentoId = 5
            });
    }

    private static void SeedCatalogo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alimento>().HasData(
            new Alimento { Id = 1, Nombre = "Avena" },
            new Alimento { Id = 2, Nombre = "Leche" },
            new Alimento { Id = 3, Nombre = "Banano" },
            new Alimento { Id = 4, Nombre = "Huevo" },
            new Alimento { Id = 5, Nombre = "Tomate" },
            new Alimento { Id = 6, Nombre = "Cebolla" },
            new Alimento { Id = 7, Nombre = "Pechuga de pollo" },
            new Alimento { Id = 8, Nombre = "Arroz" },
            new Alimento { Id = 9, Nombre = "Zanahoria" });

        modelBuilder.Entity<Receta>().HasData(
            new Receta
            {
                Id = 1,
                Nombre = "Avena con banano",
                Descripcion = "Avena cremosa con leche y banano.",
                Instrucciones = "Cocinar la avena con la leche y servir con el banano en rodajas.",
                TiempoPreparacionMinutos = 10,
                Porciones = 1,
                CostoEstimado = 1.50m,
                TipoComida = TipoComida.Desayuno
            },
            new Receta
            {
                Id = 2,
                Nombre = "Omelette de tomate",
                Descripcion = "Omelette de huevo con tomate y cebolla.",
                Instrucciones = "Sofreír el tomate y la cebolla, agregar el huevo batido y cocinar hasta cuajar.",
                TiempoPreparacionMinutos = 15,
                Porciones = 1,
                CostoEstimado = 2.25m,
                TipoComida = TipoComida.Desayuno
            },
            new Receta
            {
                Id = 3,
                Nombre = "Pollo con arroz y zanahoria",
                Descripcion = "Pechuga de pollo acompañada de arroz y zanahoria.",
                Instrucciones = "Cocinar el arroz, preparar la pechuga a la plancha y saltear la zanahoria con la cebolla.",
                TiempoPreparacionMinutos = 35,
                Porciones = 1,
                CostoEstimado = 5.75m,
                TipoComida = TipoComida.Almuerzo
            },
            new Receta
            {
                Id = 4,
                Nombre = "Arroz con huevo y tomate",
                Descripcion = "Arroz salteado con huevo y tomate.",
                Instrucciones = "Saltear el tomate, agregar el arroz cocido y mezclar con el huevo hasta que esté listo.",
                TiempoPreparacionMinutos = 25,
                Porciones = 1,
                CostoEstimado = 3.25m,
                TipoComida = TipoComida.Cena
            });

        modelBuilder.Entity<RecetaIngrediente>().HasData(
            new RecetaIngrediente
            {
                RecetaId = 1,
                AlimentoId = 1,
                Cantidad = 60m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 1,
                AlimentoId = 2,
                Cantidad = 250m,
                UnidadMedida = "ml"
            },
            new RecetaIngrediente
            {
                RecetaId = 1,
                AlimentoId = 3,
                Cantidad = 1m,
                UnidadMedida = "unidad"
            },
            new RecetaIngrediente
            {
                RecetaId = 2,
                AlimentoId = 4,
                Cantidad = 2m,
                UnidadMedida = "unidades"
            },
            new RecetaIngrediente
            {
                RecetaId = 2,
                AlimentoId = 5,
                Cantidad = 100m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 2,
                AlimentoId = 6,
                Cantidad = 30m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 3,
                AlimentoId = 7,
                Cantidad = 200m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 3,
                AlimentoId = 8,
                Cantidad = 100m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 3,
                AlimentoId = 9,
                Cantidad = 80m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 3,
                AlimentoId = 6,
                Cantidad = 30m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 4,
                AlimentoId = 8,
                Cantidad = 180m,
                UnidadMedida = "g"
            },
            new RecetaIngrediente
            {
                RecetaId = 4,
                AlimentoId = 4,
                Cantidad = 1m,
                UnidadMedida = "unidad"
            },
            new RecetaIngrediente
            {
                RecetaId = 4,
                AlimentoId = 5,
                Cantidad = 100m,
                UnidadMedida = "g"
            });
    }

    private static void SeedVerificacionRecetas(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InformacionNutricionalReceta>().HasData(
            new InformacionNutricionalReceta
            {
                RecetaId = 1,
                ProteinaGramosPorPorcion = 17.1m,
                CaloriasPorPorcion = 484.9m,
                CarbohidratosGramosPorPorcion = 79.5m,
                GrasasGramosPorPorcion = 12.4m,
                EstadoVerificacion = EstadoVerificacionNutricional.Verificada,
                FuenteVerificacion =
                    "USDA FoodData Central: FNDDS FDC 2708489; SR Legacy FDC 171265, 173944.",
                Observacion =
                    "1 porción: 60 g avena, 250 ml leche y 1 banano mediano (118 g)."
            },
            new InformacionNutricionalReceta
            {
                RecetaId = 2,
                ProteinaGramosPorPorcion = 13.8m,
                CaloriasPorPorcion = 173.0m,
                CarbohidratosGramosPorPorcion = 7.4m,
                GrasasGramosPorPorcion = 9.7m,
                EstadoVerificacion = EstadoVerificacionNutricional.Verificada,
                FuenteVerificacion =
                    "USDA FoodData Central: SR Legacy FDC 171287, 170457, 170000.",
                Observacion =
                    "1 porción: 2 huevos (100 g), 100 g tomate y 30 g cebolla."
            },
            new InformacionNutricionalReceta
            {
                RecetaId = 3,
                ProteinaGramosPorPorcion = 68.0m,
                CaloriasPorPorcion = 488.8m,
                CarbohidratosGramosPorPorcion = 38.7m,
                GrasasGramosPorPorcion = 7.0m,
                EstadoVerificacion = EstadoVerificacionNutricional.Verificada,
                FuenteVerificacion =
                    "USDA FoodData Central: SR Legacy FDC 171140, 168878, 170393, 170000.",
                Observacion =
                    "1 porción: 200 g pollo cocido, 100 g arroz cocido, 80 g zanahoria y 30 g cebolla."
            },
            new InformacionNutricionalReceta
            {
                RecetaId = 4,
                ProteinaGramosPorPorcion = 9.9m,
                CaloriasPorPorcion = 219.5m,
                CarbohidratosGramosPorPorcion = 32.5m,
                GrasasGramosPorPorcion = 5.5m,
                EstadoVerificacion = EstadoVerificacionNutricional.Verificada,
                FuenteVerificacion =
                    "USDA FoodData Central: SR Legacy FDC 171287, 170457, 168878.",
                Observacion =
                    "1 porción: 1 huevo (50 g), 100 g tomate y 180 g arroz cocido."
            });

        modelBuilder.Entity<RecetaRestriccionAlimentaria>().HasData(
            new RecetaRestriccionAlimentaria
            {
                RecetaId = 1,
                PreferenciaAlimentariaId = 3,
                Estado = EstadoCompatibilidad.NoCompatible,
                FuenteVerificacion = "Revisión del catálogo NutriPlan.",
                Observacion =
                    "La avena del catálogo no está certificada sin gluten."
            },
            new RecetaRestriccionAlimentaria
            {
                RecetaId = 2,
                PreferenciaAlimentariaId = 3,
                Estado = EstadoCompatibilidad.Compatible,
                FuenteVerificacion = "Revisión de ingredientes e instrucciones del catálogo.",
                Observacion =
                    "Huevo, tomate y cebolla; no se indican trigo, cebada, centeno ni derivados."
            },
            new RecetaRestriccionAlimentaria
            {
                RecetaId = 3,
                PreferenciaAlimentariaId = 3,
                Estado = EstadoCompatibilidad.Compatible,
                FuenteVerificacion = "Revisión de ingredientes e instrucciones del catálogo.",
                Observacion =
                    "Pollo, arroz, zanahoria y cebolla; no se indican trigo, cebada, centeno ni derivados."
            },
            new RecetaRestriccionAlimentaria
            {
                RecetaId = 4,
                PreferenciaAlimentariaId = 3,
                Estado = EstadoCompatibilidad.Compatible,
                FuenteVerificacion = "Revisión de ingredientes e instrucciones del catálogo.",
                Observacion =
                    "Huevo, tomate y arroz; no se indican trigo, cebada, centeno ni derivados."
            });
    }
}
