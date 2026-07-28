/* Sample/demo content for the travel site (idempotent). */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO

/* Site settings */
IF NOT EXISTS (SELECT 1 FROM AppSettings WHERE SettingName = 'TravelSiteSettings')
    INSERT INTO AppSettings (AppId, SettingName, Settings, AddedOn)
    VALUES (NEWID(), 'TravelSiteSettings',
    N'{"CompanyName":"Cheerful Holiday","Tagline":"Land of Majestic Himalayas","AboutShort":"Guiding travellers through the Himalayas since 2002 — treks, tours and expeditions across Nepal, Tibet, Bhutan and beyond.","Address":"110 Newplaza Rd., Putalisadak, Kathmandu, Nepal","SecondaryAddress":"B3, 2/F., Carnarvan Mansion, 12 Carnarvan Road, Tsimshatsui, Hong Kong","Phone":"+977-1-4511953","SecondaryPhone":"+852-23695333","Email":"koneyschts@gmail.com","SecondaryEmail":"koneys@mos.com.np","Facebook":"https://www.facebook.com/cheerfulholiday","Instagram":"https://www.instagram.com/cheerfulholiday","Whatsapp":"+9779851031953","FoundedYear":"2002","LicenseNo":"714/059","YearsExperience":24,"HappyTravelers":12500,"ToursCompleted":1800,"SatisfactionRate":98}',
    GETDATE());

/* Hero banners */
IF NOT EXISTS (SELECT 1 FROM HeroBanners WHERE Title = 'Journeys through the roof of the world')
    INSERT INTO HeroBanners (Title, Subtitle, CtaText, CtaUrl, DisplayOrder, IsActive, AddedOn)
    VALUES ('Journeys through the roof of the world',
            'Hand-crafted treks, tours and expeditions across Nepal, Tibet and Bhutan — guided by people who call these mountains home.',
            'Explore tours', '/tours', 1, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM HeroBanners WHERE Title = 'Walk in the shadow of Everest')
    INSERT INTO HeroBanners (Title, Subtitle, CtaText, CtaUrl, DisplayOrder, IsActive, AddedOn)
    VALUES ('Walk in the shadow of Everest',
            'From Lukla''s airstrip to Kala Patthar''s sunrise — the world''s most famous trek, done properly.',
            'Everest treks', '/destinations/everest-base-camp', 2, 1, GETDATE());

/* Testimonials */
IF NOT EXISTS (SELECT 1 FROM Testimonials WHERE CustomerName = 'Sarah Mitchell')
    INSERT INTO Testimonials (CustomerName, Country, Rating, Review, TourName, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES ('Sarah Mitchell', 'United Kingdom', 5,
            'Cheerful Holiday handled everything flawlessly — permits, lodges, even a birthday cake at 4,400 metres. Our guide Pasang read the weather and the group perfectly.',
            'Everest Base Camp Classic Trek', 1, 1, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM Testimonials WHERE CustomerName = 'Lam Wai Keung')
    INSERT INTO Testimonials (CustomerName, Country, Rating, Review, TourName, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES ('Lam Wai Keung', 'Hong Kong', 5,
            'Third trip with Koney''s team. The Hong Kong office made planning effortless and the mountain crew were outstanding. Annapurna next!',
            'Annapurna Panorama', 1, 2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM Testimonials WHERE CustomerName = 'Elena Rossi')
    INSERT INTO Testimonials (CustomerName, Country, Rating, Review, TourName, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES ('Elena Rossi', 'Italy', 5,
            'A small local company that treats you like family. Honest pricing, zero surprises, and mountains I will never forget.',
            'Langtang Valley Trek', 1, 3, 1, GETDATE());

/* Additional destinations */
IF NOT EXISTS (SELECT 1 FROM TravelDestinations WHERE Slug = 'annapurna-region')
    INSERT INTO TravelDestinations (Name, Slug, Country, Region, ShortDescription, FullDescription, Duration, BestSeason, Difficulty, Altitude, GroupSize, Included, Excluded, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES ('Annapurna Region', 'annapurna-region', 'Nepal', 'Annapurna',
            'Teahouse trails through rhododendron forests, Gurung villages and the world''s deepest gorge.',
            '<p>The Annapurna region offers Nepal''s most varied trekking — from the lush Modi Khola valley to the arid, Tibet-like landscapes north of the range.</p>',
            '5-18 Days', 'Mar-May, Oct-Nov', 'Moderate', '5,416 m', '2-14 People',
            'Licensed guide' + CHAR(10) + 'ACAP permits' + CHAR(10) + 'Teahouse accommodation',
            'International flights' + CHAR(10) + 'Personal insurance',
            1, 2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelDestinations WHERE Slug = 'langtang-valley')
    INSERT INTO TravelDestinations (Name, Slug, Country, Region, ShortDescription, FullDescription, Duration, BestSeason, Difficulty, Altitude, GroupSize, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES ('Langtang Valley', 'langtang-valley', 'Nepal', 'Langtang',
            'The closest big-mountain valley to Kathmandu — glaciers, yak pastures and Tamang heritage.',
            '<p>Langtang packs alpine drama into a short itinerary, making it perfect for travellers with limited time.</p>',
            '7-10 Days', 'Mar-May, Sep-Dec', 'Moderate', '4,984 m', '2-12 People',
            1, 3, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelDestinations WHERE Slug = 'tibet')
    INSERT INTO TravelDestinations (Name, Slug, Country, Region, ShortDescription, FullDescription, Duration, BestSeason, Difficulty, Altitude, GroupSize, DisplayOrder, IsActive, AddedOn)
    VALUES ('Tibet', 'tibet', 'China', 'Tibetan Plateau',
            'Lhasa''s golden roofs, turquoise lakes and the north face of Everest.',
            '<p>Overland journeys across the highest plateau on earth, with permits and guides fully arranged.</p>',
            '4-15 Days', 'Apr-Oct', 'Easy', '5,200 m', '2-16 People',
            4, 1, GETDATE());

/* Additional packages for Annapurna */
DECLARE @annapurna uniqueidentifier = (SELECT TOP 1 DestinationID FROM TravelDestinations WHERE Slug = 'annapurna-region');
IF @annapurna IS NOT NULL AND NOT EXISTS (SELECT 1 FROM TourPackages WHERE Slug = 'annapurna-base-camp-trek')
    INSERT INTO TourPackages (DestinationID, Name, Slug, Price, DiscountPrice, DurationDays, MaxPeople, Difficulty, Overview, Highlights, Included, Excluded, IsFeatured, IsPopular, DisplayOrder, IsActive, AddedOn)
    VALUES (@annapurna, 'Annapurna Base Camp Trek', 'annapurna-base-camp-trek', 1150, 999, 11, 14, 'Moderate',
            '<p>A natural amphitheatre of 7,000 and 8,000 metre peaks, reached on friendly teahouse trails.</p>',
            'Machhapuchhre views' + CHAR(10) + 'Jhinu hot springs' + CHAR(10) + 'Gurung villages',
            'Guide and porters' + CHAR(10) + 'All permits' + CHAR(10) + 'Teahouse lodging',
            'International flights' + CHAR(10) + 'Insurance' + CHAR(10) + 'Tips',
            1, 1, 2, 1, GETDATE());

IF @annapurna IS NOT NULL AND NOT EXISTS (SELECT 1 FROM TourPackages WHERE Slug = 'annapurna-panorama')
    INSERT INTO TourPackages (DestinationID, Name, Slug, Price, DurationDays, MaxPeople, Difficulty, Overview, Highlights, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES (@annapurna, 'Annapurna Panorama', 'annapurna-panorama', 750, 6, 14, 'Easy',
            '<p>Poon Hill sunrise and the best of the foothills in under a week — ideal for first-time trekkers.</p>',
            'Poon Hill sunrise' + CHAR(10) + 'Rhododendron forests' + CHAR(10) + 'Short and sweet',
            1, 3, 1, GETDATE());

/* General FAQs */
IF NOT EXISTS (SELECT 1 FROM TravelFaqs WHERE Question = 'Do I need previous trekking experience?')
    INSERT INTO TravelFaqs (DestinationID, Question, Answer, DisplayOrder, IsActive, AddedOn)
    VALUES (NULL, 'Do I need previous trekking experience?',
            'For most of our classic routes, no — a good level of general fitness is enough. We grade every tour (Easy to Strenuous) and our team will help you pick a journey that matches your experience.',
            1, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelFaqs WHERE Question = 'What is included in the tour price?')
    INSERT INTO TravelFaqs (DestinationID, Question, Answer, DisplayOrder, IsActive, AddedOn)
    VALUES (NULL, 'What is included in the tour price?',
            'Each tour page lists exactly what is included and excluded. Typically we cover guides, porters, permits, accommodation on the trail and domestic transfers; international flights and insurance are excluded.',
            2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelFaqs WHERE Question = 'How do I book and pay?')
    INSERT INTO TravelFaqs (DestinationID, Question, Answer, DisplayOrder, IsActive, AddedOn)
    VALUES (NULL, 'How do I book and pay?',
            'Send a booking request from any tour page. We confirm availability within 24 hours and secure your spot with a small deposit — the balance is payable on arrival in Kathmandu.',
            3, 1, GETDATE());

/* Travel information */
IF NOT EXISTS (SELECT 1 FROM TravelInformation WHERE Slug = 'nepal-visa-guide')
    INSERT INTO TravelInformation (Title, Slug, Category, Icon, Summary, Content, DisplayOrder, IsActive, AddedOn)
    VALUES ('Nepal Visa Guide', 'nepal-visa-guide', 'Visa', 'fa fa-id-card',
            'Visa on arrival is available for most nationalities at Kathmandu airport.',
            '<p>Most travellers can obtain a visa on arrival at Tribhuvan International Airport: 15 days (USD 30), 30 days (USD 50) or 90 days (USD 125). Bring a passport valid for six months and one passport photo.</p>',
            1, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelInformation WHERE Slug = 'best-seasons-weather')
    INSERT INTO TravelInformation (Title, Slug, Category, Icon, Summary, Content, DisplayOrder, IsActive, AddedOn)
    VALUES ('Best Seasons & Weather', 'best-seasons-weather', 'Weather', 'fa fa-sun-o',
            'October-November and March-May offer the most stable mountain weather.',
            '<p>Autumn (Oct-Nov) brings crystal skies after the monsoon. Spring (Mar-May) adds rhododendron blooms. Winter treks are possible at lower altitudes; monsoon season suits the rain-shadow regions of Mustang and Tibet.</p>',
            2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelInformation WHERE Slug = 'packing-checklist')
    INSERT INTO TravelInformation (Title, Slug, Category, Icon, Summary, Content, DisplayOrder, IsActive, AddedOn)
    VALUES ('Packing Checklist', 'packing-checklist', 'PackingList', 'fa fa-shopping-bag',
            'Layers beat bulk — here is exactly what to bring for a Himalayan trek.',
            '<p>Base layers, a warm mid-layer, a down jacket and a waterproof shell cover almost every situation. Broken-in boots, a 30-40L daypack, and a four-season sleeping bag complete the core kit. Detailed lists are provided with every booking.</p>',
            3, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM TravelInformation WHERE Slug = 'travel-insurance')
    INSERT INTO TravelInformation (Title, Slug, Category, Icon, Summary, Content, DisplayOrder, IsActive, AddedOn)
    VALUES ('Travel Insurance', 'travel-insurance', 'Insurance', 'fa fa-shield',
            'Insurance covering helicopter evacuation above 4,000 m is mandatory on all treks.',
            '<p>Your policy must cover emergency helicopter evacuation and treatment at your trek''s maximum altitude. We check certificates before departure — it protects you and our crew.</p>',
            4, 1, GETDATE());
GO
