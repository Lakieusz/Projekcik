CREATE TABLE maszyny (
    id uniqueidentifier PRIMARY KEY,
    nazwa nvarchar(100) NOT NULL
);

CREATE TABLE pomiary (
    id uniqueidentifier PRIMARY KEY,
    idmaszyny uniqueidentifier NOT NULL FOREIGN KEY REFERENCES maszyny(id) ON DELETE CASCADE,
    ruchlancuchanasekunde float NOT NULL,
    numerartykulu nvarchar(100),
    status int NOT NULL,
    czaspomiaru datetimeoffset NOT NULL
);