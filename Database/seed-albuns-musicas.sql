-- =============================================================
-- Music Hub: carga de artistas, álbuns e músicas
-- Pode ser executado mais de uma vez: só insere o que ainda não existe.
-- Requer as imagens em wwwroot/imgs/Artistas e wwwroot/imgs/Albuns.
-- =============================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

-- Categorias
IF NOT EXISTS (SELECT 1 FROM CATEGORIA WHERE Nome = N'Rock') INSERT INTO CATEGORIA (Nome) VALUES (N'Rock');
IF NOT EXISTS (SELECT 1 FROM CATEGORIA WHERE Nome = N'Pop')  INSERT INTO CATEGORIA (Nome) VALUES (N'Pop');

-- Artistas
INSERT INTO ARTISTA (Nome, CaminhoFoto)
SELECT v.Nome, v.CaminhoFoto
FROM (VALUES
    ('Pink Floyd',               '/imgs/Artistas/ef01bb39ac2f4e2c995ac5ea23240388.webp'),
    ('Electric Light Orchestra', '/imgs/Artistas/08e38fe7fb4e4b0fb75424a2bc9b24d6.jpg'),
    ('King Crimson',             '/imgs/Artistas/25722f41698d4fc7890c4e74d2549d16.jpg')
) v (Nome, CaminhoFoto)
WHERE NOT EXISTS (SELECT 1 FROM ARTISTA a WHERE a.Nome = v.Nome);

-- Álbuns
INSERT INTO ALBUM (IdArtista, IdCategoria, NomeAlbum, CaminhoFoto, DataLancamento)
SELECT ar.IdArtista, c.IdCategoria, v.NomeAlbum, v.CaminhoFoto, v.DataLancamento
FROM (VALUES
    ('Pink Floyd',               'Rock', 'The Dark Side of the Moon',        '/imgs/Albuns/72011a3ef3064c6b83e61ef19e4c689d.webp', '1973-03-23'),
    ('Pink Floyd',               'Rock', 'The Piper at the Gates of Dawn',   '/imgs/Albuns/d1bfa7ab58c54b168f06c882f7be3497.webp', '1967-08-04'),
    ('Pink Floyd',               'Pop',  'Meddle',                           '/imgs/Albuns/48ea8c16adf84d918d3432d8fbab5834.webp', '1971-11-05'),
    ('Electric Light Orchestra', 'Pop',  'Eldorado',                         '/imgs/Albuns/07cf82bed316475e89ae2e57b8d65869.webp', '1974-10-01'),
    ('Electric Light Orchestra', 'Pop',  'A New World Record',               '/imgs/Albuns/2a434362a5bb47f4af31fffc76d1b1d7.webp', '1976-10-15'),
    ('Electric Light Orchestra', 'Pop',  'Out of the Blue',                  '/imgs/Albuns/361178cdd06c426d8469c45226543119.webp', '1977-10-03'),
    ('King Crimson',             'Rock', 'In the Court of the Crimson King', '/imgs/Albuns/3f7a9be5de87414cbb007fd2a4a7bf09.webp', '1969-10-10'),
    ('King Crimson',             'Rock', 'Red',                              '/imgs/Albuns/39c9fd456ae44fdf8f05d3024bd8f81b.webp', '1974-10-06'),
    ('King Crimson',             'Rock', 'Larks'' Tongues in Aspic',         '/imgs/Albuns/c5158fef32e642aa91ed83a8ca13db95.webp', '1973-03-23')
) v (Artista, Categoria, NomeAlbum, CaminhoFoto, DataLancamento)
JOIN ARTISTA ar ON ar.Nome = v.Artista
JOIN CATEGORIA c ON c.Nome = v.Categoria
WHERE NOT EXISTS (SELECT 1 FROM ALBUM a WHERE a.NomeAlbum = v.NomeAlbum AND a.IdArtista = ar.IdArtista);

-- Músicas (na ordem do disco; artista, categoria, capa e data vêm do álbum)
-- CaminhoAudio = link de busca no Spotify da faixa
INSERT INTO MUSICA (IdArtista, IdAlbum, IdCategoria, NomeMusica, CaminhoAudio, CaminhoFoto, DataLancamento)
SELECT a.IdArtista, a.IdAlbum, a.IdCategoria, v.NomeMusica,
       'https://open.spotify.com/search/' + REPLACE(ar.Nome, ' ', '%20') + '%20' + v.Busca,
       a.CaminhoFoto, a.DataLancamento
FROM (VALUES
    ('The Dark Side of the Moon', 1, 'Speak to Me', 'Speak%20to%20Me'),
    ('The Dark Side of the Moon', 2, 'Breathe (In the Air)', 'Breathe%20(In%20the%20Air)'),
    ('The Dark Side of the Moon', 3, 'On the Run', 'On%20the%20Run'),
    ('The Dark Side of the Moon', 4, 'Time', 'Time'),
    ('The Dark Side of the Moon', 5, 'The Great Gig in the Sky', 'The%20Great%20Gig%20in%20the%20Sky'),
    ('The Dark Side of the Moon', 6, 'Money', 'Money'),
    ('The Dark Side of the Moon', 7, 'Us and Them', 'Us%20and%20Them'),
    ('The Dark Side of the Moon', 8, 'Any Colour You Like', 'Any%20Colour%20You%20Like'),
    ('The Dark Side of the Moon', 9, 'Brain Damage', 'Brain%20Damage'),
    ('The Dark Side of the Moon', 10, 'Eclipse', 'Eclipse'),
    ('The Piper at the Gates of Dawn', 1, 'Astronomy Domine', 'Astronomy%20Domine'),
    ('The Piper at the Gates of Dawn', 2, 'Lucifer Sam', 'Lucifer%20Sam'),
    ('The Piper at the Gates of Dawn', 3, 'Matilda Mother', 'Matilda%20Mother'),
    ('The Piper at the Gates of Dawn', 4, 'Flaming', 'Flaming'),
    ('The Piper at the Gates of Dawn', 5, 'Pow R. Toc H.', 'Pow%20R.%20Toc%20H.'),
    ('The Piper at the Gates of Dawn', 6, 'Take Up Thy Stethoscope and Walk', 'Take%20Up%20Thy%20Stethoscope%20and%20Walk'),
    ('The Piper at the Gates of Dawn', 7, 'Interstellar Overdrive', 'Interstellar%20Overdrive'),
    ('The Piper at the Gates of Dawn', 8, 'The Gnome', 'The%20Gnome'),
    ('The Piper at the Gates of Dawn', 9, 'Chapter 24', 'Chapter%2024'),
    ('The Piper at the Gates of Dawn', 10, 'The Scarecrow', 'The%20Scarecrow'),
    ('The Piper at the Gates of Dawn', 11, 'Bike', 'Bike'),
    ('Meddle', 1, 'One of These Days', 'One%20of%20These%20Days'),
    ('Meddle', 2, 'A Pillow of Winds', 'A%20Pillow%20of%20Winds'),
    ('Meddle', 3, 'Fearless', 'Fearless'),
    ('Meddle', 4, 'San Tropez', 'San%20Tropez'),
    ('Meddle', 5, 'Seamus', 'Seamus'),
    ('Meddle', 6, 'Echoes', 'Echoes'),
    ('Eldorado', 1, 'Eldorado Overture', 'Eldorado%20Overture'),
    ('Eldorado', 2, 'Can''t Get It Out of My Head', 'Can%27t%20Get%20It%20Out%20of%20My%20Head'),
    ('Eldorado', 3, 'Boy Blue', 'Boy%20Blue'),
    ('Eldorado', 4, 'Laredo Tornado', 'Laredo%20Tornado'),
    ('Eldorado', 5, 'Poor Boy (The Greenwood)', 'Poor%20Boy%20(The%20Greenwood)'),
    ('Eldorado', 6, 'Mister Kingdom', 'Mister%20Kingdom'),
    ('Eldorado', 7, 'Nobody''s Child', 'Nobody%27s%20Child'),
    ('Eldorado', 8, 'Illusions in G Major', 'Illusions%20in%20G%20Major'),
    ('Eldorado', 9, 'Eldorado', 'Eldorado'),
    ('Eldorado', 10, 'Eldorado Finale', 'Eldorado%20Finale'),
    ('A New World Record', 1, 'Tightrope', 'Tightrope'),
    ('A New World Record', 2, 'Telephone Line', 'Telephone%20Line'),
    ('A New World Record', 3, 'Rockaria!', 'Rockaria!'),
    ('A New World Record', 4, 'Mission (A World Record)', 'Mission%20(A%20World%20Record)'),
    ('A New World Record', 5, 'So Fine', 'So%20Fine'),
    ('A New World Record', 6, 'Livin'' Thing', 'Livin%27%20Thing'),
    ('A New World Record', 7, 'Above the Clouds', 'Above%20the%20Clouds'),
    ('A New World Record', 8, 'Do Ya', 'Do%20Ya'),
    ('A New World Record', 9, 'Shangri-La', 'Shangri-La'),
    ('Out of the Blue', 1, 'Turn to Stone', 'Turn%20to%20Stone'),
    ('Out of the Blue', 2, 'It''s Over', 'It%27s%20Over'),
    ('Out of the Blue', 3, 'Sweet Talkin'' Woman', 'Sweet%20Talkin%27%20Woman'),
    ('Out of the Blue', 4, 'Across the Border', 'Across%20the%20Border'),
    ('Out of the Blue', 5, 'Night in the City', 'Night%20in%20the%20City'),
    ('Out of the Blue', 6, 'Starlight', 'Starlight'),
    ('Out of the Blue', 7, 'Jungle', 'Jungle'),
    ('Out of the Blue', 8, 'Believe Me Now', 'Believe%20Me%20Now'),
    ('Out of the Blue', 9, 'Steppin'' Out', 'Steppin%27%20Out'),
    ('Out of the Blue', 10, 'Standin'' in the Rain', 'Standin%27%20in%20the%20Rain'),
    ('Out of the Blue', 11, 'Big Wheels', 'Big%20Wheels'),
    ('Out of the Blue', 12, 'Summer and Lightning', 'Summer%20and%20Lightning'),
    ('Out of the Blue', 13, 'Mr. Blue Sky', 'Mr.%20Blue%20Sky'),
    ('Out of the Blue', 14, 'Sweet Is the Night', 'Sweet%20Is%20the%20Night'),
    ('Out of the Blue', 15, 'The Whale', 'The%20Whale'),
    ('Out of the Blue', 16, 'Birmingham Blues', 'Birmingham%20Blues'),
    ('Out of the Blue', 17, 'Wild West Hero', 'Wild%20West%20Hero'),
    ('In the Court of the Crimson King', 1, '21st Century Schizoid Man', '21st%20Century%20Schizoid%20Man'),
    ('In the Court of the Crimson King', 2, 'I Talk to the Wind', 'I%20Talk%20to%20the%20Wind'),
    ('In the Court of the Crimson King', 3, 'Epitaph', 'Epitaph'),
    ('In the Court of the Crimson King', 4, 'Moonchild', 'Moonchild'),
    ('In the Court of the Crimson King', 5, 'The Court of the Crimson King', 'The%20Court%20of%20the%20Crimson%20King'),
    ('Red', 1, 'Red', 'Red'),
    ('Red', 2, 'Fallen Angel', 'Fallen%20Angel'),
    ('Red', 3, 'One More Red Nightmare', 'One%20More%20Red%20Nightmare'),
    ('Red', 4, 'Providence', 'Providence'),
    ('Red', 5, 'Starless', 'Starless'),
    ('Larks'' Tongues in Aspic', 1, 'Larks'' Tongues in Aspic, Part One', 'Larks%27%20Tongues%20in%20Aspic%2C%20Part%20One'),
    ('Larks'' Tongues in Aspic', 2, 'Book of Saturday', 'Book%20of%20Saturday'),
    ('Larks'' Tongues in Aspic', 3, 'Exiles', 'Exiles'),
    ('Larks'' Tongues in Aspic', 4, 'Easy Money', 'Easy%20Money'),
    ('Larks'' Tongues in Aspic', 5, 'The Talking Drum', 'The%20Talking%20Drum'),
    ('Larks'' Tongues in Aspic', 6, 'Larks'' Tongues in Aspic, Part Two', 'Larks%27%20Tongues%20in%20Aspic%2C%20Part%20Two')
) v (NomeAlbum, Faixa, NomeMusica, Busca)
JOIN ALBUM a ON a.NomeAlbum = v.NomeAlbum
JOIN ARTISTA ar ON ar.IdArtista = a.IdArtista
WHERE NOT EXISTS (SELECT 1 FROM MUSICA m WHERE m.IdAlbum = a.IdAlbum AND m.NomeMusica = v.NomeMusica)
ORDER BY a.IdAlbum, v.Faixa;

COMMIT;
