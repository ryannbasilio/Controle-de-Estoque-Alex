CREATE TABLE alimento (
  id_alimento INT IDENTITY(1,1) PRIMARY KEY,
  nome VARCHAR(100) NOT NULL,
  quantidade INT DEFAULT 0,
  preco DECIMAL(10,2) NOT NULL,   
  tipoproduto VARCHAR(50) NOT NULL,  -- ex: Fruta, Legume, Bebida, Carne, Laticínio
  status BIT NOT NULL DEFAULT 1
);

