INSERT INTO TB_CATEGORIAS (Name) VALUES (N'Canecas'), (N'Decoração'), (N'Periféricos'), (N'Vestuário');

INSERT INTO TB_PRODUTOS (Id, CategoryId, Name, Description, Price, Stock)
SELECT NEWID(), category.Id, product.Name, product.Description, product.Price, product.Stock
FROM (VALUES
    (N'Canecas',     N'Caneca VS Code',               N'Caneca para programador da IDE VS Code.',                                69.90, 12),
    (N'Canecas',     N'Caneca código Python',         N'Caneca para programadores Python.',                                      69.90,  8),
    (N'Decoração',   N'Almofada Javascript',          N'Almofada da linguagem de programação Javascript.',                       49.90, 20),
    (N'Decoração',   N'Adesivos programação',         N'Adesivos com diversas linguagens de programação e outras tecnologias.', 79.90, 50),
    (N'Periféricos', N'Teclado Keychron Q1 Pro',      N'Switch Keychron K Pro banana, RGB Backlight + Knob.',                   899.90,  3),
    (N'Vestuário',   N'Camiseta Python',              N'Camiseta com estampa da linguagem de programação Python.',               89.90, 15)
) AS product (Category, Name, Description, Price, Stock)
JOIN TB_CATEGORIAS AS category ON category.Name = product.Category;
