using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddValidatedRecipeCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TiempoPreparacionMinutos",
                table: "Recetas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "CostoEstimado",
                table: "Recetas",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<string>(
                name: "EstadoPreparacion",
                table: "RecetaIngredientes",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.Sql(
                """
                INSERT INTO Alimentos (Id, Nombre)
                SELECT seed.Id, seed.Nombre
                FROM (
                    SELECT 10 AS Id, 'Quinua' AS Nombre
                    UNION ALL SELECT 11, 'Bebida de soya'
                    UNION ALL SELECT 12, 'Manzana'
                    UNION ALL SELECT 13, 'Camote'
                    UNION ALL SELECT 14, 'Palta'
                    UNION ALL SELECT 15, 'Choclo'
                    UNION ALL SELECT 16, 'Limón'
                    UNION ALL SELECT 17, 'Sal'
                    UNION ALL SELECT 18, 'Kiwicha'
                    UNION ALL SELECT 19, 'Papaya'
                    UNION ALL SELECT 20, 'Garbanzo'
                    UNION ALL SELECT 21, 'Espinaca'
                    UNION ALL SELECT 22, 'Aceite vegetal'
                    UNION ALL SELECT 23, 'Ajo'
                    UNION ALL SELECT 24, 'Comino'
                    UNION ALL SELECT 25, 'Yuca'
                    UNION ALL SELECT 26, 'Pepino'
                    UNION ALL SELECT 27, 'Brócoli'
                    UNION ALL SELECT 28, 'Pimiento'
                    UNION ALL SELECT 29, 'Tofu'
                    UNION ALL SELECT 30, 'Lenteja'
                    UNION ALL SELECT 31, 'Zapallo'
                    UNION ALL SELECT 32, 'Frejol'
                    UNION ALL SELECT 33, 'Papa'
                ) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Alimentos existing
                    WHERE existing.Id = seed.Id
                       OR existing.Nombre = seed.Nombre
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO Recetas
                    (Id, Nombre, Descripcion, Instrucciones,
                     TiempoPreparacionMinutos, Porciones, CostoEstimado, TipoComida)
                SELECT seed.Id, seed.Nombre, seed.Descripcion, seed.Instrucciones,
                       seed.TiempoPreparacionMinutos, seed.Porciones,
                       seed.CostoEstimado, seed.TipoComida
                FROM (
                    SELECT 5 AS Id,
                           'Quinua con manzana y soya' AS Nombre,
                           'Quinua con manzana y soya' AS Descripcion,
                           '1. Revisar y lavar la quinua.\n2. Cocinarla con agua. Cantidad de agua: Pendiente de estandarización.\n3. Escurrir si queda agua y dejar enfriar ligeramente.\n4. Lavar, retirar semillas y cortar la manzana.\n5. Servir la quinua con la bebida de soya y la manzana.' AS Instrucciones,
                           NULL AS TiempoPreparacionMinutos, 1 AS Porciones,
                           NULL AS CostoEstimado, 'Desayuno' AS TipoComida
                    UNION ALL
                    SELECT 6, 'Camote con palta y choclo', 'Camote con palta y choclo',
                           '1. Lavar y preparar el camote.\n2. Cocinarlo con agua o al vapor. Agua: Pendiente de estandarización.\n3. Cocinar el choclo y escurrirlo. Agua: Pendiente de estandarización.\n4. Cortar el camote y la palta.\n5. Mezclar con el choclo, jugo de limón y sal.\n6. Servir inmediatamente.',
                           NULL, 1, NULL, 'Desayuno'
                    UNION ALL
                    SELECT 7, 'Kiwicha con papaya y soya', 'Kiwicha con papaya y soya',
                           '1. Revisar y lavar la kiwicha.\n2. Cocinarla con agua. Cantidad: Pendiente de estandarización.\n3. Escurrir si corresponde y dejar enfriar.\n4. Pelar, retirar semillas y cortar la papaya.\n5. Servir la kiwicha con la bebida de soya y la papaya.',
                           NULL, 1, NULL, 'Desayuno'
                    UNION ALL
                    SELECT 8, 'Garbanzo con espinaca y camote', 'Garbanzo con espinaca y camote',
                           '1. Revisar y lavar el garbanzo.\n2. Remojarlo. Agua y tiempo de remojo: Pendientes de estandarización.\n3. Cocer el garbanzo hasta que esté tierno y escurrirlo. Agua: Pendiente de estandarización.\n4. Cocinar el camote y escurrirlo. Agua: Pendiente de estandarización.\n5. Calentar el aceite y saltear el ajo y el comino.\n6. Añadir el garbanzo, el camote y la espinaca.\n7. Cocinar hasta que la espinaca reduzca y agregar la sal.',
                           NULL, 1, NULL, 'Desayuno'
                    UNION ALL
                    SELECT 9, 'Yuca con palta y pepino', 'Yuca con palta y pepino',
                           '1. Lavar, pelar y cortar la yuca.\n2. Cocinarla hasta que esté tierna. Agua: Pendiente de estandarización.\n3. Escurrir y retirar la fibra central si corresponde.\n4. Lavar y cortar el pepino y la palta.\n5. Mezclar los ingredientes con limón y sal.\n6. Servir.',
                           NULL, 1, NULL, 'Desayuno'
                    UNION ALL
                    SELECT 10, 'Quinua con brócoli y pimiento', 'Quinua con brócoli y pimiento',
                           '1. Lavar la quinua.\n2. Cocinarla con agua. Cantidad: Pendiente de estandarización.\n3. Cocinar o escaldar el brócoli. Agua: Pendiente de estandarización.\n4. Calentar el aceite y saltear ajo y pimiento.\n5. Añadir el brócoli y la quinua cocida.\n6. Mezclar y agregar la sal.',
                           NULL, 1, NULL, 'Desayuno'
                    UNION ALL
                    SELECT 11, 'Choclo con tofu y palta', 'Choclo con tofu y palta',
                           '1. Cocinar el choclo y escurrirlo. Agua: Pendiente de estandarización.\n2. Cortar el tofu.\n3. Calentar el tofu en una sartén limpia, sin agregar ingredientes adicionales.\n4. Incorporar el choclo y retirar del fuego.\n5. Añadir la palta, el limón y la sal.\n6. Mezclar suavemente y servir.',
                           NULL, 1, NULL, 'Desayuno'
                    UNION ALL
                    SELECT 12, 'Lentejas con quinua y zapallo', 'Lentejas con quinua y zapallo',
                           '1. Lavar las lentejas y la quinua.\n2. Cocinar las lentejas hasta que estén tiernas. Agua: Pendiente de estandarización.\n3. Cocinar la quinua por separado. Agua: Pendiente de estandarización.\n4. Cocinar el zapallo y escurrirlo. Agua: Pendiente de estandarización.\n5. Calentar el aceite y saltear el ajo y el comino.\n6. Añadir lentejas, quinua y zapallo.\n7. Mezclar y agregar la sal.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 13, 'Frejol con yuca y ensalada', 'Frejol con yuca y ensalada',
                           '1. Remojar el frejol. Agua y tiempo: Pendientes de estandarización.\n2. Cocerlo hasta que esté tierno y escurrirlo. Agua: Pendiente de estandarización.\n3. Cocinar la yuca y escurrirla. Agua: Pendiente de estandarización.\n4. Calentar el aceite y saltear ajo y comino.\n5. Añadir el frejol y la yuca.\n6. Cortar tomate y cebolla.\n7. Mezclarlos con limón y sal para preparar la ensalada.\n8. Servir el frejol y la yuca junto con la ensalada.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 14, 'Garbanzos con papa y brócoli', 'Garbanzos con papa y brócoli',
                           '1. Remojar el garbanzo. Agua y tiempo: Pendientes de estandarización.\n2. Cocerlo hasta que esté tierno y escurrirlo. Agua: Pendiente de estandarización.\n3. Cocinar la papa y el brócoli por separado. Agua: Pendiente de estandarización.\n4. Calentar el aceite y saltear ajo y comino.\n5. Añadir garbanzo, papa y brócoli.\n6. Agregar la sal y servir con la palta.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 15, 'Tacu tacu vegetal', 'Tacu tacu vegetal',
                           '1. Remojar el frejol. Agua y tiempo: Pendientes de estandarización.\n2. Cocer el frejol y escurrirlo. Agua: Pendiente de estandarización.\n3. Cocinar el arroz y escurrirlo. Agua: Pendiente de estandarización.\n4. Machacar o mezclar el frejol y el arroz.\n5. Añadir ajo, comino y sal.\n6. Formar el tacu tacu.\n7. Dorarlo en el aceite por ambos lados.\n8. Cortar el pepino y aliñarlo con limón.\n9. Servir el tacu tacu con el pepino.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 16, 'Tofu saltado con quinua', 'Tofu saltado con quinua',
                           '1. Lavar y cocinar la quinua. Agua: Pendiente de estandarización.\n2. Cortar tofu, pimiento, brócoli y cebolla.\n3. Calentar el aceite y saltear ajo y comino.\n4. Añadir el tofu y dorarlo.\n5. Incorporar cebolla, pimiento y brócoli.\n6. Cocinar hasta alcanzar la textura prevista.\n7. Agregar la sal y servir junto con la quinua.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 17, 'Lentejas con camote y espinaca', 'Lentejas con camote y espinaca',
                           '1. Lavar y cocinar las lentejas. Agua: Pendiente de estandarización.\n2. Cocinar el camote y escurrirlo. Agua: Pendiente de estandarización.\n3. Calentar el aceite y saltear ajo y comino.\n4. Añadir el tomate y la espinaca.\n5. Incorporar las lentejas y el camote.\n6. Agregar la sal y servir.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 18, 'Quinua con choclo, garbanzo y palta', 'Quinua con choclo, garbanzo y palta',
                           '1. Remojar y cocinar el garbanzo. Agua y tiempo: Pendientes de estandarización.\n2. Lavar y cocinar la quinua. Agua: Pendiente de estandarización.\n3. Cocinar el choclo y escurrirlo. Agua: Pendiente de estandarización.\n4. Calentar el aceite y saltear ajo y comino.\n5. Incorporar quinua, garbanzo y choclo.\n6. Añadir la palta, el limón y la sal.\n7. Mezclar suavemente y servir.',
                           NULL, 1, NULL, 'Almuerzo'
                    UNION ALL
                    SELECT 19, 'Sopa de quinua y zapallo', 'Sopa de quinua y zapallo',
                           '1. Lavar la quinua.\n2. Calentar el aceite y saltear cebolla, ajo y comino.\n3. Añadir el zapallo.\n4. Agregar agua para la sopa. Cantidad: Pendiente de estandarización.\n5. Incorporar la quinua y cocinar hasta que esté tierna.\n6. Añadir la espinaca al final de la cocción.\n7. Agregar la sal y servir.',
                           NULL, 1, NULL, 'Cena'
                    UNION ALL
                    SELECT 20, 'Garbanzo con papa, pepino y palta', 'Garbanzo con papa, pepino y palta',
                           '1. Remojar y cocinar el garbanzo. Agua y tiempo: Pendientes de estandarización.\n2. Cocinar la papa y escurrirla. Agua: Pendiente de estandarización.\n3. Calentar el aceite y saltear ajo y comino.\n4. Incorporar garbanzo y papa.\n5. Cortar pepino y palta.\n6. Mezclar con limón y sal.\n7. Servir junto con la preparación caliente o tibia.',
                           NULL, 1, NULL, 'Cena'
                    UNION ALL
                    SELECT 21, 'Tofu con yuca y brócoli', 'Tofu con yuca y brócoli',
                           '1. Lavar, pelar y cortar la yuca.\n2. Cocinarla hasta que esté tierna y escurrirla. Agua: Pendiente de estandarización.\n3. Cocinar o escaldar el brócoli. Agua: Pendiente de estandarización.\n4. Cortar tofu y pimiento.\n5. Calentar el aceite y saltear ajo y comino.\n6. Añadir el tofu y dorarlo.\n7. Incorporar yuca, brócoli y pimiento.\n8. Agregar la sal y servir.',
                           NULL, 1, NULL, 'Cena'
                    UNION ALL
                    SELECT 22, 'Causa vegetal', 'Causa vegetal',
                           '1. Cocinar la papa y el choclo. Agua: Pendiente de estandarización.\n2. Escurrir la papa y retirar la piel si corresponde.\n3. Prensar o triturar la papa.\n4. Incorporar aceite, ajo, limón y sal.\n5. Cortar la palta.\n6. Armar la causa alternando papa, palta y choclo.\n7. Servir fría o a temperatura segura.',
                           NULL, 1, NULL, 'Cena'
                    UNION ALL
                    SELECT 23, 'Camote relleno de lentejas', 'Camote relleno de lentejas',
                           '1. Cocinar el camote. Agua: Pendiente de estandarización.\n2. Lavar y cocinar las lentejas. Agua: Pendiente de estandarización.\n3. Calentar el aceite y saltear ajo y comino.\n4. Añadir la espinaca y cocinar hasta que reduzca.\n5. Mezclar la espinaca con las lentejas y la sal.\n6. Abrir el camote cocido.\n7. Rellenarlo con la mezcla de lentejas y espinaca.',
                           NULL, 1, NULL, 'Cena'
                    UNION ALL
                    SELECT 24, 'Yuca con frejol y tomate', 'Yuca con frejol y tomate',
                           '1. Remojar el frejol. Agua y tiempo: Pendientes de estandarización.\n2. Cocerlo hasta que esté tierno y escurrirlo. Agua: Pendiente de estandarización.\n3. Cocinar la yuca y escurrirla. Agua: Pendiente de estandarización.\n4. Calentar el aceite y saltear ajo y comino.\n5. Añadir frejol y yuca.\n6. Incorporar tomate y cebolla picados.\n7. Agregar la sal, mezclar y servir.',
                           NULL, 1, NULL, 'Cena'
                    UNION ALL
                    SELECT 25, 'Quinua con brócoli, zapallo y tofu', 'Quinua con brócoli, zapallo y tofu',
                           '1. Lavar y cocinar la quinua. Agua: Pendiente de estandarización.\n2. Cocinar o escaldar el brócoli y el zapallo. Agua: Pendiente de estandarización.\n3. Cortar el tofu.\n4. Calentar el aceite y saltear ajo y comino.\n5. Añadir el tofu y dorarlo.\n6. Incorporar brócoli, zapallo y quinua.\n7. Agregar la sal, mezclar y servir.',
                           NULL, 1, NULL, 'Cena'
                ) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Recetas existing
                    WHERE existing.Id = seed.Id
                       OR existing.Nombre = seed.Nombre
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT IGNORE INTO RecetaIngredientes
                    (RecetaId, AlimentoId, Cantidad, UnidadMedida, EstadoPreparacion)
                VALUES
                    (5, 10, 60, 'g', 'Seco'),
                    (5, 11, 250, 'ml', NULL),
                    (5, 12, 120, 'g', 'Crudo comestible'),
                    (6, 13, 200, 'g', 'Crudo comestible'),
                    (6, 14, 60, 'g', 'Crudo comestible'),
                    (6, 15, 80, 'g', 'Crudo comestible'),
                    (6, 16, 10, 'ml', 'Crudo comestible'),
                    (6, 17, 1, 'g', NULL),
                    (7, 18, 50, 'g', 'Seco'),
                    (7, 11, 250, 'ml', NULL),
                    (7, 19, 150, 'g', 'Crudo comestible'),
                    (8, 20, 60, 'g', 'Seco'),
                    (8, 21, 60, 'g', 'Crudo comestible'),
                    (8, 13, 150, 'g', 'Crudo comestible'),
                    (8, 22, 5, 'g', NULL),
                    (8, 23, 3, 'g', 'Crudo comestible'),
                    (8, 24, 0.5, 'g', 'Semilla'),
                    (8, 17, 1, 'g', NULL),
                    (9, 25, 180, 'g', 'Crudo comestible'),
                    (9, 14, 70, 'g', 'Crudo comestible'),
                    (9, 26, 80, 'g', 'Crudo comestible'),
                    (9, 16, 10, 'ml', 'Crudo comestible'),
                    (9, 17, 1, 'g', NULL),
                    (10, 10, 60, 'g', 'Seco'),
                    (10, 27, 100, 'g', 'Crudo comestible'),
                    (10, 28, 60, 'g', 'Crudo comestible'),
                    (10, 22, 5, 'g', NULL),
                    (10, 23, 3, 'g', 'Crudo comestible'),
                    (10, 17, 1, 'g', NULL),
                    (11, 15, 150, 'g', 'Crudo comestible'),
                    (11, 29, 100, 'g', NULL),
                    (11, 14, 50, 'g', 'Crudo comestible'),
                    (11, 16, 10, 'ml', 'Crudo comestible'),
                    (11, 17, 1, 'g', NULL),
                    (12, 30, 60, 'g', 'Seco'),
                    (12, 10, 50, 'g', 'Seco'),
                    (12, 31, 120, 'g', 'Crudo comestible'),
                    (12, 22, 5, 'g', NULL),
                    (12, 23, 3, 'g', 'Crudo comestible'),
                    (12, 24, 0.5, 'g', 'Semilla'),
                    (12, 17, 1, 'g', NULL),
                    (13, 32, 60, 'g', 'Seco'),
                    (13, 25, 150, 'g', 'Crudo comestible'),
                    (13, 5, 100, 'g', 'Crudo comestible'),
                    (13, 6, 30, 'g', 'Crudo comestible'),
                    (13, 22, 5, 'g', NULL),
                    (13, 23, 3, 'g', 'Crudo comestible'),
                    (13, 24, 0.5, 'g', 'Semilla'),
                    (13, 17, 1, 'g', NULL),
                    (13, 16, 10, 'ml', 'Crudo comestible'),
                    (14, 20, 60, 'g', 'Seco'),
                    (14, 33, 180, 'g', 'Crudo comestible'),
                    (14, 27, 100, 'g', 'Crudo comestible'),
                    (14, 14, 50, 'g', 'Crudo comestible'),
                    (14, 22, 5, 'g', NULL),
                    (14, 23, 3, 'g', 'Crudo comestible'),
                    (14, 24, 0.5, 'g', 'Semilla'),
                    (14, 17, 1, 'g', NULL),
                    (15, 32, 50, 'g', 'Seco'),
                    (15, 8, 60, 'g', 'Seco'),
                    (15, 26, 100, 'g', 'Crudo comestible'),
                    (15, 22, 5, 'g', NULL),
                    (15, 23, 3, 'g', 'Crudo comestible'),
                    (15, 24, 0.5, 'g', 'Semilla'),
                    (15, 17, 1, 'g', NULL),
                    (15, 16, 10, 'ml', 'Crudo comestible'),
                    (16, 29, 180, 'g', NULL),
                    (16, 10, 50, 'g', 'Seco'),
                    (16, 28, 80, 'g', 'Crudo comestible'),
                    (16, 27, 100, 'g', 'Crudo comestible'),
                    (16, 6, 30, 'g', 'Crudo comestible'),
                    (16, 22, 5, 'g', NULL),
                    (16, 23, 3, 'g', 'Crudo comestible'),
                    (16, 24, 0.5, 'g', 'Semilla'),
                    (16, 17, 1, 'g', NULL),
                    (17, 30, 60, 'g', 'Seco'),
                    (17, 13, 180, 'g', 'Crudo comestible'),
                    (17, 21, 80, 'g', 'Crudo comestible'),
                    (17, 5, 80, 'g', 'Crudo comestible'),
                    (17, 22, 5, 'g', NULL),
                    (17, 23, 3, 'g', 'Crudo comestible'),
                    (17, 24, 0.5, 'g', 'Semilla'),
                    (17, 17, 1, 'g', NULL),
                    (18, 10, 60, 'g', 'Seco'),
                    (18, 15, 100, 'g', 'Crudo comestible'),
                    (18, 20, 50, 'g', 'Seco'),
                    (18, 14, 60, 'g', 'Crudo comestible'),
                    (18, 22, 5, 'g', NULL),
                    (18, 23, 3, 'g', 'Crudo comestible'),
                    (18, 24, 0.5, 'g', 'Semilla'),
                    (18, 17, 1, 'g', NULL),
                    (18, 16, 10, 'ml', 'Crudo comestible'),
                    (19, 10, 50, 'g', 'Seco'),
                    (19, 31, 200, 'g', 'Crudo comestible'),
                    (19, 21, 80, 'g', 'Crudo comestible'),
                    (19, 6, 30, 'g', 'Crudo comestible'),
                    (19, 22, 3, 'g', NULL),
                    (19, 23, 3, 'g', 'Crudo comestible'),
                    (19, 24, 0.5, 'g', 'Semilla'),
                    (19, 17, 1, 'g', NULL),
                    (20, 20, 50, 'g', 'Seco'),
                    (20, 33, 150, 'g', 'Crudo comestible'),
                    (20, 26, 100, 'g', 'Crudo comestible'),
                    (20, 14, 60, 'g', 'Crudo comestible'),
                    (20, 16, 10, 'ml', 'Crudo comestible'),
                    (20, 22, 3, 'g', NULL),
                    (20, 23, 3, 'g', 'Crudo comestible'),
                    (20, 24, 0.5, 'g', 'Semilla'),
                    (20, 17, 1, 'g', NULL),
                    (21, 29, 160, 'g', NULL),
                    (21, 25, 160, 'g', 'Crudo comestible'),
                    (21, 27, 100, 'g', 'Crudo comestible'),
                    (21, 28, 70, 'g', 'Crudo comestible'),
                    (21, 22, 5, 'g', NULL),
                    (21, 23, 3, 'g', 'Crudo comestible'),
                    (21, 17, 1, 'g', NULL),
                    (21, 24, 0.5, 'g', 'Semilla'),
                    (22, 33, 220, 'g', 'Crudo comestible'),
                    (22, 14, 70, 'g', 'Crudo comestible'),
                    (22, 15, 80, 'g', 'Crudo comestible'),
                    (22, 16, 10, 'ml', 'Crudo comestible'),
                    (22, 22, 3, 'g', NULL),
                    (22, 23, 3, 'g', 'Crudo comestible'),
                    (22, 17, 1, 'g', NULL),
                    (23, 13, 220, 'g', 'Crudo comestible'),
                    (23, 30, 50, 'g', 'Seco'),
                    (23, 21, 70, 'g', 'Crudo comestible'),
                    (23, 22, 3, 'g', NULL),
                    (23, 23, 3, 'g', 'Crudo comestible'),
                    (23, 24, 0.5, 'g', 'Semilla'),
                    (23, 17, 1, 'g', NULL),
                    (24, 25, 180, 'g', 'Crudo comestible'),
                    (24, 32, 50, 'g', 'Seco'),
                    (24, 5, 100, 'g', 'Crudo comestible'),
                    (24, 6, 30, 'g', 'Crudo comestible'),
                    (24, 22, 5, 'g', NULL),
                    (24, 23, 3, 'g', 'Crudo comestible'),
                    (24, 24, 0.5, 'g', 'Semilla'),
                    (24, 17, 1, 'g', NULL),
                    (25, 10, 50, 'g', 'Seco'),
                    (25, 27, 120, 'g', 'Crudo comestible'),
                    (25, 31, 150, 'g', 'Crudo comestible'),
                    (25, 29, 100, 'g', NULL),
                    (25, 22, 5, 'g', NULL),
                    (25, 23, 3, 'g', 'Crudo comestible'),
                    (25, 24, 0.5, 'g', 'Semilla'),
                    (25, 17, 1, 'g', NULL);
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO InformacionNutricionalRecetas
                    (RecetaId, ProteinaGramosPorPorcion, CaloriasPorPorcion,
                     CarbohidratosGramosPorPorcion, GrasasGramosPorPorcion,
                     EstadoVerificacion, FuenteVerificacion, Observacion)
                SELECT seed.RecetaId, seed.Proteina, seed.Calorias,
                       seed.Carbohidratos, seed.Grasas, 'NoVerificada',
                       'Ficha documental corregida NutriPlan; referencias TPCA y USDA fijadas en el documento.',
                       'Nutrición calculada según la ficha documental corregida. Pendiente de verificación independiente.'
                FROM (
                    SELECT 5 AS RecetaId, 17.0 AS Proteina, 358.4 AS Calorias, 60.4 AS Carbohidratos, 9.5 AS Grasas
                    UNION ALL SELECT 6, 6.9, 376.1, 78.8, 8.6
                    UNION ALL SELECT 7, 16.2, 311.0, 50.2, 8.9
                    UNION ALL SELECT 8, 16.1, 402.5, 81.1, 9.5
                    UNION ALL SELECT 9, 2.9, 308.1, 64.2, 9.8
                    UNION ALL SELECT 10, 12.3, 296.4, 47.3, 11.0
                    UNION ALL SELECT 11, 23.1, 367.9, 48.3, 16.2
                    UNION ALL SELECT 12, 22.7, 399.7, 86.0, 9.1
                    UNION ALL SELECT 13, 15.7, 393.7, 93.6, 7.4
                    UNION ALL SELECT 14, 19.3, 479.1, 86.1, 16.1
                    UNION ALL SELECT 15, 16.4, 394.4, 81.3, 6.7
                    UNION ALL SELECT 16, 42.9, 541.5, 50.2, 26.5
                    UNION ALL SELECT 17, 21.2, 403.1, 91.9, 7.4
                    UNION ALL SELECT 18, 20.9, 581.5, 104.5, 20.1
                    UNION ALL SELECT 19, 15.2, 329.0, 66.7, 7.8
                    UNION ALL SELECT 20, 13.8, 398.9, 73.2, 13.6
                    UNION ALL SELECT 21, 33.7, 515.0, 63.7, 22.1
                    UNION ALL SELECT 22, 8.7, 398.6, 77.1, 12.7
                    UNION ALL SELECT 23, 18.4, 391.7, 92.3, 5.1
                    UNION ALL SELECT 24, 13.7, 401.7, 96.1, 7.3
                    UNION ALL SELECT 25, 31.8, 469.6, 60.8, 18.8
                ) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM InformacionNutricionalRecetas existing
                    WHERE existing.RecetaId = seed.RecetaId
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT IGNORE INTO RecetasRestriccionesAlimentarias
                    (RecetaId, PreferenciaAlimentariaId, Estado,
                     FuenteVerificacion, Observacion)
                VALUES
                    (5, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (5, 2, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (5, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (5, 4, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (6, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (6, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (6, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (6, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (7, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (7, 2, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (7, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (7, 4, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (8, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (8, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (8, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (8, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (9, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (9, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (9, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (9, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (10, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (10, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (10, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (10, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (11, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (11, 2, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (11, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (11, 4, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (12, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (12, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (12, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (12, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (13, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (13, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (13, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (13, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (14, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (14, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (14, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (14, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (15, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (15, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (15, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (15, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (16, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (16, 2, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (16, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (16, 4, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (17, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (17, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (17, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (17, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (18, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (18, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (18, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (18, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (19, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (19, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (19, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (19, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (20, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (20, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (20, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (20, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (21, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (21, 2, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (21, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (21, 4, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (22, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (22, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (22, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (22, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (23, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (23, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (23, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (23, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (24, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (24, 2, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (24, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (24, 4, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (25, 1, 'Compatible', 'Ficha documental corregida NutriPlan.', 'Compatibilidad documentada como Compatible.'),
                    (25, 2, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.'),
                    (25, 3, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Sin gluten: NoVerificada.'),
                    (25, 4, 'NoVerificada', 'Ficha documental corregida NutriPlan.', 'Compatibilidad pendiente de verificación.');
                """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se eliminan recetas, ingredientes, nutrición ni compatibilidades.
            // Puede haber menús históricos que referencien el catálogo nuevo.
        }
    }
}
