BEGIN TRANSACTION;

/* CREATE TABLES */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
CREATE TABLE [dbo].[ads](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[language_id] [int] NOT NULL,
	[name] [nvarchar](50) COLLATE Latin1_General_CI_AI NOT NULL,
	[ad_slot] [nvarchar](50) COLLATE Latin1_General_CI_AI NOT NULL,
	[ad_code] [nvarchar](max) COLLATE Latin1_General_CI_AI NOT NULL,
	[inactive] [tinyint] NOT NULL);

/* CREATE PRIMARY KEYS */
ALTER TABLE [dbo].[ads] ADD CONSTRAINT [PK_ads] PRIMARY KEY NONCLUSTERED ([id] ASC) WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF);

/* CREATE CLUSTERED INDEXES */
CREATE CLUSTERED INDEX [CDX_ads] ON [dbo].[ads] ([id] ASC);

/* CREATE FOREIGN KEYS */
ALTER TABLE [dbo].[ads] WITH CHECK ADD CONSTRAINT [FK_ads_languages] FOREIGN KEY([language_id]) REFERENCES [dbo].[languages] ([id]);
ALTER TABLE [dbo].[ads] CHECK CONSTRAINT [FK_ads_languages];

/* STATIC TEXTS */
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ad',1,'Annons');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ad_code',1,'Annonskod');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ad_slot',1,'Annonsplats');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ads',1,'Annonser');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('cookie_consent',1,'Cookies hjälper oss att tillhandahålla våra tjänster. Genom att använda våra tjänster samtycker du till att vi använder cookies. Läs mer i vår sekretesspolicy.');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ad',2,'Ad');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ad_code',2,'Ad code');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ad_slot',2,'Ad slot');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('ads',2,'Ads');
INSERT INTO dbo.static_texts (id, language_id, value) VALUES ('cookie_consent',2,'Cookies help us deliver our services. By using our services you agree to our use of cookies. Read more in our Privacy Policy.');

/* EXCECUTE THE TRANSACTION */
COMMIT;
