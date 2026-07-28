/* =====================================================================
   Cheerful Holiday — Real content migration from cheerfulholiday.com
   Replaces placeholder/demo destinations, packages and testimonials with
   real destinations, packages and business facts sourced from the live
   WordPress site (content + stats verified 2026-07-20). Day-by-day
   itinerary content is written by us following standard, well-documented
   routes for each named trek (the live site does not yet publish
   itineraries), matching the real duration/elevation/difficulty each
   package states on cheerfulholiday.com.
   Idempotent: safe to re-run (clears prior travel content each time).
   ===================================================================== */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------- Clear demo content ---------------- */
DELETE FROM TourBookings;   -- clears the dev/test bookings created while verifying the upload-path fix
DELETE FROM TravelInquiries WHERE PackageID IS NOT NULL OR DestinationID IS NOT NULL;
DELETE FROM TourItineraryDays;
DELETE FROM TourPackages;
DELETE FROM TravelDestinations;
DELETE FROM Testimonials; -- no real testimonials published yet on the live site; leave empty for admin to add
DELETE FROM HeroBanners;
GO

/* ---------------- Destinations ---------------- */
DECLARE @annapurna uniqueidentifier = 'A0000000-0000-0000-0000-000000000001';
DECLARE @everest   uniqueidentifier = 'A0000000-0000-0000-0000-000000000002';
DECLARE @langtang  uniqueidentifier = 'A0000000-0000-0000-0000-000000000003';
DECLARE @kanchenjunga uniqueidentifier = 'A0000000-0000-0000-0000-000000000004';
DECLARE @kathmanduvalley uniqueidentifier = 'A0000000-0000-0000-0000-000000000005';
DECLARE @tibet uniqueidentifier = 'A0000000-0000-0000-0000-000000000006';
DECLARE @bhutan uniqueidentifier = 'A0000000-0000-0000-0000-000000000007';
DECLARE @china uniqueidentifier = 'A0000000-0000-0000-0000-000000000008';

INSERT INTO TravelDestinations
(DestinationID, Name, Slug, Country, Region, ShortDescription, FullDescription, HeroImage, BannerImage, GalleryJson,
 Duration, BestSeason, Difficulty, Altitude, GroupSize, MapEmbed, Included, Excluded,
 MetaTitle, MetaDescription, IsFeatured, DisplayOrder, IsActive, AddedOn)
VALUES
(@annapurna, N'Annapurna Region', 'annapurna-region', N'Nepal', N'Annapurna',
 N'Nepal''s most popular trekking region — teahouse trails through rhododendron forests, Gurung villages and dramatic mountain amphitheatres.',
 N'<p>The Annapurna Region is one of Nepal''s most popular trekking destinations, offering a wide range of trails from short and easy hikes to long and challenging adventures. From the lakeside town of Pokhara, trails climb through terraced farmland, rhododendron forest and Gurung and Magar villages into a natural amphitheatre ringed by peaks over 7,000m — including Annapurna I, Machhapuchhre (Fishtail) and Dhaulagiri.</p>',
 N'\media\travel\gallery\annapurna-background.jpg', N'\media\travel\gallery\fewa-lake-background-scaled.jpg',
 N'["\\media\\travel\\gallery\\on-the-way-to-ghandruk.jpg","\\media\\travel\\gallery\\hotel-milan-ghandruk.jpg","\\media\\travel\\gallery\\fewa-lake-background-scaled.jpg"]',
 N'5-10 Days', N'Mar-May, Sep-Nov', N'Easy to Moderate', N'4,500 m', N'2-12 People', NULL,
 N'Professional licensed trekking guide' + CHAR(13)+CHAR(10) + N'Porter service' + CHAR(13)+CHAR(10) + N'Teahouse/lodge accommodation on trek' + CHAR(13)+CHAR(10) + N'All meals on trek' + CHAR(13)+CHAR(10) + N'ACAP and TIMS permits' + CHAR(13)+CHAR(10) + N'Airport/hotel transfers in Pokhara',
 N'International airfare and Nepal visa fee' + CHAR(13)+CHAR(10) + N'Travel and rescue insurance' + CHAR(13)+CHAR(10) + N'Personal trekking gear' + CHAR(13)+CHAR(10) + N'Hot showers/battery charging on trek' + CHAR(13)+CHAR(10) + N'Tips and personal expenses',
 N'Annapurna Region Trekking', N'Trek the Annapurna Region with Cheerful Holiday — Annapurna Base Camp, Poon Hill, Mardi Himal and more.', 1, 1, 1, GETDATE()),

(@everest, N'Everest Region', 'everest-region', N'Nepal', N'Khumbu',
 N'Home to the world''s highest peak — Sherpa villages, ancient monasteries and the legendary trail to Everest Base Camp.',
 N'<p>The Everest Region (Khumbu) is Nepal''s most iconic trekking destination, home to Sagarmatha (Mount Everest) and the Sherpa communities who have guided climbers here for generations. Trails wind through Sagarmatha National Park past prayer flags, mani walls and the monastery at Tengboche, with the massive peaks of Everest, Lhotse, Ama Dablam and Nuptse rising above the trail.</p>',
 N'\media\travel\gallery\trekkers-ridge-gokyo.webp', N'\media\travel\gallery\dsc-6359.jpg',
 N'["\\media\\travel\\gallery\\dsc-6359.jpg","\\media\\travel\\gallery\\2008-02-03-scaled.jpg"]',
 N'5-14 Days', N'Mar-May, Sep-Nov', N'Moderate', N'5,550 m', N'2-12 People', NULL,
 N'Domestic flights (Kathmandu-Lukla return)' + CHAR(13)+CHAR(10) + N'Professional licensed trekking guide' + CHAR(13)+CHAR(10) + N'Porter service' + CHAR(13)+CHAR(10) + N'Teahouse/lodge accommodation on trek' + CHAR(13)+CHAR(10) + N'All meals on trek' + CHAR(13)+CHAR(10) + N'Sagarmatha National Park and local area permits',
 N'International airfare and Nepal visa fee' + CHAR(13)+CHAR(10) + N'Travel and rescue insurance' + CHAR(13)+CHAR(10) + N'Personal trekking gear' + CHAR(13)+CHAR(10) + N'Hot showers/battery charging/WiFi on trek' + CHAR(13)+CHAR(10) + N'Tips and personal expenses',
 N'Everest Region Trekking', N'Trek to Everest Base Camp and the Khumbu with Cheerful Holiday — licensed Sherpa guides since 2002.', 1, 2, 1, GETDATE()),

(@langtang, N'Langtang Region', 'langtang-region', N'Nepal', N'Langtang',
 N'The closest Himalayan trekking region to Kathmandu — glacial valleys, Tamang heritage villages and the sacred lakes of Gosaikunda.',
 N'<p>Just north of Kathmandu, the Langtang Region packs dramatic alpine scenery into a short travel window. The trail follows the Langtang Khola through forests of oak and bamboo into a glacier-carved valley beneath Langtang Lirung, and climbs to the sacred alpine lakes of Gosaikunda. The region is home to the Tamang people, whose heritage trail passes through traditional villages, hot springs and Buddhist gompas.</p>',
 N'\media\travel\gallery\about-2008-scaled.jpg', N'\media\travel\gallery\untitled-design-scaled.jpg',
 N'["\\media\\travel\\gallery\\untitled-design-scaled.jpg"]',
 N'5-8 Days', N'Mar-May, Sep-Dec', N'Moderate', N'4,380 m', N'2-12 People', NULL,
 N'Ground transport (Kathmandu-Syabrubesi/Dhunche return)' + CHAR(13)+CHAR(10) + N'Professional licensed trekking guide' + CHAR(13)+CHAR(10) + N'Porter service' + CHAR(13)+CHAR(10) + N'Teahouse/lodge accommodation on trek' + CHAR(13)+CHAR(10) + N'All meals on trek' + CHAR(13)+CHAR(10) + N'Langtang National Park permit and TIMS',
 N'International airfare and Nepal visa fee' + CHAR(13)+CHAR(10) + N'Travel and rescue insurance' + CHAR(13)+CHAR(10) + N'Personal trekking gear' + CHAR(13)+CHAR(10) + N'Hot showers/battery charging on trek' + CHAR(13)+CHAR(10) + N'Tips and personal expenses',
 N'Langtang Region Trekking', N'Trek the Langtang Valley, Tamang Heritage Trail and Gosaikunda with Cheerful Holiday.', 1, 3, 1, GETDATE()),

(@kanchenjunga, N'Kanchenjunga Region', 'kanchenjunga-region', N'Nepal', N'Kanchenjunga',
 N'Nepal''s remote far east — a wild, uncrowded circuit around the world''s third-highest mountain.',
 N'<p>Tucked against the Sikkim border in Nepal''s far east, the Kanchenjunga Region remains one of the least-visited corners of the Himalaya. Restricted-area trekking permits keep visitor numbers low, and trails pass through rhododendron and bamboo forest, remote Limbu and Rai villages, and high alpine terrain beneath Kanchenjunga (8,586m), the world''s third-highest peak. A recently extended road to Sekathum has shortened the classic approach considerably.</p>',
 N'\media\travel\gallery\kanchanjangha.jpg', N'\media\travel\gallery\kanchenjunga-base-camp-trek.jpg',
 N'["\\media\\travel\\gallery\\kanchenjunga-base-camp-trek.jpg"]',
 N'12-22 Days', N'Mar-May, Sep-Nov', N'Challenging', N'5,143 m', N'2-10 People', NULL,
 N'Restricted area permit (special permit + TIMS)' + CHAR(13)+CHAR(10) + N'Professional licensed trekking guide' + CHAR(13)+CHAR(10) + N'Porter service' + CHAR(13)+CHAR(10) + N'Teahouse and camping accommodation on trek' + CHAR(13)+CHAR(10) + N'All meals on trek' + CHAR(13)+CHAR(10) + N'Ground transport to/from Taplejung',
 N'International airfare and Nepal visa fee' + CHAR(13)+CHAR(10) + N'Travel and rescue insurance' + CHAR(13)+CHAR(10) + N'Personal trekking and camping gear' + CHAR(13)+CHAR(10) + N'Tips and personal expenses',
 N'Kanchenjunga Region Trekking', N'Remote Kanchenjunga base camp and circuit treks with Cheerful Holiday.', 0, 4, 1, GETDATE()),

(@kathmanduvalley, N'Kathmandu Valley & Culture', 'kathmandu-valley-culture', N'Nepal', N'Kathmandu Valley',
 N'Nepal''s Hindu and Buddhist heritage in one valley — UNESCO durbar squares, ancient stupas and hilltop sunrise views.',
 N'<p>Nepal is a unique blend of Hindu and Buddhist traditions, making it a hub of Eastern philosophy and spirituality. The Kathmandu Valley alone holds seven of Nepal''s UNESCO World Heritage Sites — from the royal palace complexes of Kathmandu, Patan and Bhaktapur Durbar Squares to the great stupas of Boudhanath and Swayambhunath and the sacred Hindu temple of Pashupatinath. Day trips reach the hilltop viewpoint of Nagarkot and, further afield, Lumbini — the birthplace of the Buddha.</p>',
 N'\media\travel\destinations\basantapur-durbar-square.jpg', N'\media\travel\destinations\changu-narayan-temple.jpg',
 N'["\\media\\travel\\destinations\\pashupatinath-temple.webp","\\media\\travel\\destinations\\changu-narayan-temple.jpg","\\media\\travel\\destinations\\boudhanath-stupa.webp","\\media\\travel\\destinations\\lumbini.jpg","\\media\\travel\\destinations\\nagarkot-hotel-view.jpg"]',
 N'1-4 Days', N'Year round', N'Easy', N'2,195 m', N'2-16 People', N'https://maps.google.com/maps?q=Kathmandu%20Durbar%20Square&t=m&z=13&output=embed&iwloc=near',
 N'Private vehicle transport' + CHAR(13)+CHAR(10) + N'English-speaking licensed guide' + CHAR(13)+CHAR(10) + N'Monument entry fees' + CHAR(13)+CHAR(10) + N'Airport/hotel transfers',
 N'International airfare and Nepal visa fee' + CHAR(13)+CHAR(10) + N'Accommodation (unless booked separately)' + CHAR(13)+CHAR(10) + N'Meals' + CHAR(13)+CHAR(10) + N'Tips and personal expenses',
 N'Kathmandu Valley Cultural Tours', N'UNESCO heritage tours and day hikes around the Kathmandu Valley with Cheerful Holiday.', 0, 5, 1, GETDATE()),

(@tibet, N'Tibet', 'tibet', N'Tibet', N'Tibetan Plateau',
 N'The Roof of the World — Lhasa''s golden monasteries, turquoise lakes and the north face of Everest.',
 N'<p>Tibet, known as the "Roof of the World," is a vast and elevated plateau encompassing some of the planet''s most majestic and spiritual landscapes. Defined by its profound Tibetan Buddhist heritage — ancient monasteries, vibrant prayer flags and the rhythmic devotion of its people — Tibet offers an environment of unparalleled grandeur, from high-altitude deserts and turquoise lakes to the formidable presence of Mount Everest itself.</p><p>A journey to Tibet is less a typical vacation and more a transformative passage: the bustling Barkhor Circuit in Lhasa, where commerce and devotion intertwine, against the profound silence of a remote Himalayan valley.</p>',
 N'\media\travel\destinations\mount-kailash-tibet.jpg', N'\media\travel\destinations\tibet-hero-qq.jpg',
 N'["\\media\\travel\\destinations\\tibet-hero-qq.jpg","\\media\\travel\\destinations\\tibet-qr.jpg","\\media\\travel\\gallery\\lhasa-potala-palace.jpg"]',
 N'8 Days', N'Year round', N'Moderate', N'5,010 m', N'Group and Private', NULL,
 N'Private vehicle transport as per itinerary' + CHAR(13)+CHAR(10) + N'English-speaking local guide' + CHAR(13)+CHAR(10) + N'Tibet Travel Permit and entry fees' + CHAR(13)+CHAR(10) + N'Accommodation as per itinerary' + CHAR(13)+CHAR(10) + N'Meals as specified',
 N'International/regional flights' + CHAR(13)+CHAR(10) + N'China/Tibet visa fees' + CHAR(13)+CHAR(10) + N'Travel insurance' + CHAR(13)+CHAR(10) + N'Personal expenses and tips',
 N'Tibet Tours', N'Overland Tibet tours from Kathmandu to Lhasa and Everest Base Camp with Cheerful Holiday.', 1, 6, 1, GETDATE()),

(@bhutan, N'Bhutan', 'bhutan', N'Bhutan', N'Western Bhutan',
 N'The Land of Gross National Happiness — cliffside monasteries, dzong fortresses and pristine Himalayan valleys.',
 N'<p>Nestled in the eastern Himalayas, the Kingdom of Bhutan is a land of profound spirituality and pristine natural beauty, renowned not for gross domestic product but for its unique philosophy of Gross National Happiness. This ancient Buddhist kingdom, with its dramatic fortresses (dzongs) and prayer-flag adorned landscapes, offers a timeless journey into a culture carefully preserved amid towering peaks.</p><p>From lush subtropical valleys to soaring snow-capped mountains, Bhutan is a sanctuary for rare wildlife and a destination for travelers seeking peace, trekking adventures or spiritual solace — whether exploring the cliffside Tiger''s Nest Monastery or witnessing a vibrant monastic festival.</p>',
 N'\media\travel\destinations\bhutan-landscape.jpg', N'\media\travel\destinations\buddha-statues-bhutan.jpg',
 N'["\\media\\travel\\destinations\\buddha-statues-bhutan.jpg"]',
 N'8 Days', N'Year round', N'Easy', N'3,120 m', N'Group and Private', NULL,
 N'Private vehicle transport as per itinerary' + CHAR(13)+CHAR(10) + N'English-speaking local guide' + CHAR(13)+CHAR(10) + N'Bhutan visa and Sustainable Development Fee' + CHAR(13)+CHAR(10) + N'Accommodation as per itinerary' + CHAR(13)+CHAR(10) + N'All meals',
 N'International/regional flights' + CHAR(13)+CHAR(10) + N'Travel insurance' + CHAR(13)+CHAR(10) + N'Personal expenses and tips',
 N'Bhutan Tours', N'Bhutan city tours and the Tiger''s Nest hike with Cheerful Holiday.', 1, 7, 1, GETDATE()),

(@china, N'China', 'china', N'China', NULL,
 N'From the Forbidden City to the Great Wall — thousands of years of civilization meeting a rapidly modern nation.',
 N'<p>China, officially the People''s Republic of China, is a vast nation where an unbroken civilization spanning thousands of years converges with breathtaking modern ambition. From the imperial grandeur of the Forbidden City in Beijing to the futuristic skyline of Shanghai''s Pudong district, the country presents a stunning dialogue between profound history and rapid 21st-century evolution — felt in the enduring philosophies of Confucianism, the ancient artistry of calligraphy and porcelain, and architectural marvels like the Great Wall.</p><p><strong>China tours are offered strictly on a custom request basis.</strong> We do not operate fixed departures or pre-published itineraries for China — each trip is designed around your travel dates, group size, preferred cities and experiences, and budget. Contact us with your requirements and our team will prepare a personalised itinerary and quotation.</p>',
 N'\media\travel\gallery\china-main.jpeg', N'\media\travel\gallery\china-1.jpg',
 N'["\\media\\travel\\gallery\\china-1.jpg","\\media\\travel\\gallery\\china-2.png","\\media\\travel\\gallery\\china-3.jpg"]',
 N'Flexible', N'Year round', N'Easy', NULL, N'Custom', NULL,
 NULL, NULL,
 N'China Tours — Custom Itineraries', N'Fully customised China tours designed around your dates, cities and budget.', 0, 8, 1, GETDATE());
GO

/* ---------------- Tour Packages ---------------- */
DECLARE @annapurna uniqueidentifier = 'A0000000-0000-0000-0000-000000000001';
DECLARE @everest   uniqueidentifier = 'A0000000-0000-0000-0000-000000000002';
DECLARE @langtang  uniqueidentifier = 'A0000000-0000-0000-0000-000000000003';
DECLARE @kanchenjunga uniqueidentifier = 'A0000000-0000-0000-0000-000000000004';
DECLARE @kathmanduvalley uniqueidentifier = 'A0000000-0000-0000-0000-000000000005';
DECLARE @tibet uniqueidentifier = 'A0000000-0000-0000-0000-000000000006';
DECLARE @bhutan uniqueidentifier = 'A0000000-0000-0000-0000-000000000007';
DECLARE @china uniqueidentifier = 'A0000000-0000-0000-0000-000000000008';

DECLARE @trekIncluded nvarchar(max) = N'Airport pickup and drop-off' + CHAR(13)+CHAR(10) + N'All necessary trekking permits (TIMS, national park/conservation fees)' + CHAR(13)+CHAR(10) + N'Professional licensed trekking guide' + CHAR(13)+CHAR(10) + N'Porter service (1 porter per 2 trekkers)' + CHAR(13)+CHAR(10) + N'Teahouse/lodge accommodation on trek' + CHAR(13)+CHAR(10) + N'Three meals a day on trek' + CHAR(13)+CHAR(10) + N'Domestic flights or ground transport as per itinerary' + CHAR(13)+CHAR(10) + N'First aid kit and basic medical support';
DECLARE @trekExcluded nvarchar(max) = N'International airfare' + CHAR(13)+CHAR(10) + N'Nepal entry visa fee' + CHAR(13)+CHAR(10) + N'Travel and rescue insurance' + CHAR(13)+CHAR(10) + N'Personal trekking gear and equipment' + CHAR(13)+CHAR(10) + N'Alcoholic and bottled beverages' + CHAR(13)+CHAR(10) + N'Hot showers and battery charging on trek' + CHAR(13)+CHAR(10) + N'Tips for guide and porter' + CHAR(13)+CHAR(10) + N'Personal expenses';
DECLARE @tourIncluded nvarchar(max) = N'Private vehicle transport as per itinerary' + CHAR(13)+CHAR(10) + N'English-speaking local guide' + CHAR(13)+CHAR(10) + N'Accommodation as per itinerary' + CHAR(13)+CHAR(10) + N'Meals as specified' + CHAR(13)+CHAR(10) + N'All permits and entry fees' + CHAR(13)+CHAR(10) + N'Airport transfers';
DECLARE @tourExcluded nvarchar(max) = N'International/regional flights' + CHAR(13)+CHAR(10) + N'Visa fees' + CHAR(13)+CHAR(10) + N'Travel insurance' + CHAR(13)+CHAR(10) + N'Personal expenses and tips' + CHAR(13)+CHAR(10) + N'Alcoholic beverages';

INSERT INTO TourPackages
(PackageID, DestinationID, Name, Slug, Price, DiscountPrice, DurationDays, MaxPeople, Difficulty,
 Overview, Highlights, Included, Excluded, GalleryJson, HeroImage,
 MetaTitle, MetaDescription, IsFeatured, IsPopular, DisplayOrder, IsActive, AddedOn)
VALUES

-- ===== Annapurna Region =====
('B0000000-0000-0000-0000-000000000001', @annapurna, N'Annapurna Base Camp Trek', 'annapurna-base-camp-trek',
 1350, 1199, 10, 12, N'Moderate',
 N'<p>Trek into the natural amphitheatre at the foot of Annapurna I (8,091m), one of the most dramatic mountain panoramas on earth. The trail climbs through Gurung villages, dense rhododendron forest and the Modi Khola gorge to Annapurna Base Camp at 4,130m, framed on three sides by 7,000m+ peaks.</p>',
 N'Panoramic 360° mountain amphitheatre at ABC' + CHAR(13)+CHAR(10) + N'Machhapuchhre (Fishtail) close-up views' + CHAR(13)+CHAR(10) + N'Jhinu Danda natural hot springs' + CHAR(13)+CHAR(10) + N'Gurung and Magar village culture',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\on-the-way-to-ghandruk.jpg',
 N'Annapurna Base Camp Trek — 10 Days', N'10-day Annapurna Base Camp trek with Cheerful Holiday, reaching the 4,130m Annapurna Sanctuary.',
 1, 1, 1, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000002', @annapurna, N'Ghorepani Poon Hill Trek', 'ghorepani-poon-hill-trek',
 750, NULL, 5, 12, N'Easy to Moderate',
 N'<p>The classic short introduction to the Annapurna foothills. A sunrise from Poon Hill (3,210m) reveals an unbroken Himalayan panorama from Dhaulagiri to Annapurna South, and the trail winds home through rhododendron forest and the traditional Gurung village of Ghandruk.</p>',
 N'Sunrise over the Annapurna and Dhaulagiri ranges from Poon Hill' + CHAR(13)+CHAR(10) + N'Rhododendron forest (spectacular Mar-Apr)' + CHAR(13)+CHAR(10) + N'Ghandruk Gurung village and museum' + CHAR(13)+CHAR(10) + N'Short, family-friendly itinerary',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\hotel-milan-ghandruk.jpg',
 N'Ghorepani Poon Hill Trek — 5 Days', N'5-day Poon Hill trek from Pokhara with Cheerful Holiday — sunrise over the Annapurna range.',
 1, 1, 2, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000003', @annapurna, N'Mardi Himal Trek', 'mardi-himal-trek',
 950, NULL, 8, 10, N'Moderate',
 N'<p>One of Nepal''s best "off the beaten track" treks, climbing a narrow forested ridge to a high viewpoint directly beneath Machhapuchhre (Fishtail) and Mardi Himal. Far quieter than the classic Annapurna trails, with dramatic close-range mountain views from High Camp.</p>',
 N'Close-up Machhapuchhre (Fishtail) views' + CHAR(13)+CHAR(10) + N'Quiet ridge-line trail, fewer crowds' + CHAR(13)+CHAR(10) + N'High Camp viewpoint at 4,500m' + CHAR(13)+CHAR(10) + N'Rhododendron and oak forest',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\fewa-lake-background-scaled.jpg',
 N'Mardi Himal Trek — 8 Days', N'8-day Mardi Himal trek with Cheerful Holiday — a quiet ridge-line trail beneath Machhapuchhre.',
 0, 1, 3, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000004', @annapurna, N'Thamdanda Trek', 'thamdanda-trek',
 650, NULL, 8, 10, N'Easy',
 N'<p>A gentle, extendable village-to-village trek in the foothills near Pokhara, ideal for travellers who want an easy walking pace with genuine Gurung village life, terraced farmland and forest trails rather than high-altitude terrain.</p>',
 N'Easy pace (2-3 hours walking per day)' + CHAR(13)+CHAR(10) + N'Authentic village homestays and teahouses' + CHAR(13)+CHAR(10) + N'Terraced farmland and forest trails' + CHAR(13)+CHAR(10) + N'Extendable itinerary',
 @trekIncluded, @trekExcluded, NULL, NULL,
 N'Thamdanda Trek — 8 Days', N'Easy 8-day Thamdanda village trek near Pokhara with Cheerful Holiday.',
 0, 0, 4, 1, GETDATE()),

-- ===== Everest Region =====
('B0000000-0000-0000-0000-000000000005', @everest, N'Everest Base Camp Trek', 'everest-base-camp-trek',
 1650, 1499, 14, 12, N'Moderate',
 N'<p>The world''s most famous trek: fly into Lukla, follow the Dudh Kosi valley through Sherpa villages and Sagarmatha National Park to Everest Base Camp (5,364m) and the sunrise viewpoint of Kala Patthar (5,545m), with Everest, Lhotse, Nuptse and Ama Dablam towering overhead.</p>',
 N'Standing at Everest Base Camp (5,364m)' + CHAR(13)+CHAR(10) + N'Sunrise over Everest from Kala Patthar' + CHAR(13)+CHAR(10) + N'Tengboche Monastery' + CHAR(13)+CHAR(10) + N'Sherpa culture in Namche Bazaar',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\trekkers-ridge-gokyo.webp',
 N'Everest Base Camp Trek — 14 Days', N'14-day Everest Base Camp trek with Cheerful Holiday — Kala Patthar sunrise included.',
 1, 1, 1, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000006', @everest, N'Tengboche Trek', 'tengboche-trek',
 950, NULL, 7, 12, N'Moderate',
 N'<p>A shorter Khumbu introduction reaching Tengboche Monastery (3,870m), the spiritual heart of the Everest region, with a full acclimatization day in Namche Bazaar and sweeping views of Everest, Ama Dablam and Thamserku along the way.</p>',
 N'Tengboche Monastery and its Everest backdrop' + CHAR(13)+CHAR(10) + N'Namche Bazaar, the Sherpa capital' + CHAR(13)+CHAR(10) + N'Everest View Hotel viewpoint' + CHAR(13)+CHAR(10) + N'Shorter, lower-altitude itinerary',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\dsc-6359.jpg',
 N'Tengboche Trek — 7 Days', N'7-day Tengboche Monastery trek with Cheerful Holiday, a shorter taste of the Everest region.',
 0, 0, 2, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000007', @everest, N'Everest View Point Trek', 'everest-view-point-trek',
 1400, NULL, 5, 12, N'Moderate',
 N'<p>A fast-paced express itinerary for travellers short on time: fly to Lukla, push up the Khumbu valley through Namche and Tengboche to a high viewpoint above Dingboche for a close, unobstructed view of Everest, before a rapid descent back to Lukla.</p>',
 N'Everest views without the full 2-week itinerary' + CHAR(13)+CHAR(10) + N'Namche Bazaar and Tengboche Monastery' + CHAR(13)+CHAR(10) + N'High alpine viewpoint above 5,500m' + CHAR(13)+CHAR(10) + N'Ideal for time-limited, fit trekkers',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\2008-02-03-scaled.jpg',
 N'Everest View Point Trek — 5 Days', N'5-day express Everest viewpoint trek with Cheerful Holiday.',
 0, 0, 3, 1, GETDATE()),

-- ===== Langtang Region =====
('B0000000-0000-0000-0000-000000000008', @langtang, N'Tamang Heritage Trail', 'tamang-heritage-trail',
 900, NULL, 8, 12, N'Moderate',
 N'<p>A cultural trekking route through traditional Tamang villages on the Tibet border, visiting the hot springs at Tatopani and the hilltop viewpoint of Nagthali, well away from the busier Langtang valley trail.</p>',
 N'Traditional Tamang villages and homestays' + CHAR(13)+CHAR(10) + N'Tatopani natural hot springs' + CHAR(13)+CHAR(10) + N'Nagthali hilltop viewpoint' + CHAR(13)+CHAR(10) + N'Langtang Lirung and Ganesh Himal views',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\about-2008-scaled.jpg',
 N'Tamang Heritage Trail — 8 Days', N'8-day Tamang Heritage Trail with Cheerful Holiday — culture and hot springs near Langtang.',
 0, 0, 1, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000009', @langtang, N'Gosaikunda Circuit Trek', 'gosaikunda-circuit-trek',
 950, NULL, 8, 12, N'Moderate',
 N'<p>Combines the glacial Langtang valley with the sacred alpine lakes of Gosaikunda (4,380m), a major Hindu and Buddhist pilgrimage site, crossing high ridgelines between Kyanjin Gompa and the lakes.</p>',
 N'Langtang Valley beneath Langtang Lirung' + CHAR(13)+CHAR(10) + N'Sacred Gosaikunda alpine lakes' + CHAR(13)+CHAR(10) + N'Kyanjin Gompa and Tserko Ri viewpoint' + CHAR(13)+CHAR(10) + N'High ridgeline crossing',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\untitled-design-scaled.jpg',
 N'Gosaikunda Circuit Trek — 8 Days', N'8-day Langtang Valley and Gosaikunda circuit trek with Cheerful Holiday.',
 1, 0, 2, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000010', @langtang, N'Gosaikunda Trek', 'gosaikunda-trek',
 650, NULL, 5, 12, N'Moderate',
 N'<p>A direct route to the sacred lakes of Gosaikunda (4,380m) via Sing Gompa, without the full Langtang valley detour — a shorter, focused pilgrimage-and-mountain-views trek.</p>',
 N'Direct route to Gosaikunda lakes' + CHAR(13)+CHAR(10) + N'Sing Gompa cheese factory and monastery' + CHAR(13)+CHAR(10) + N'Shorter, 5-day itinerary' + CHAR(13)+CHAR(10) + N'Langtang and Ganesh Himal views',
 @trekIncluded, @trekExcluded, NULL, NULL,
 N'Gosaikunda Trek — 5 Days', N'5-day Gosaikunda lakes trek with Cheerful Holiday via Sing Gompa.',
 0, 0, 3, 1, GETDATE()),

-- ===== Kanchenjunga Region =====
('B0000000-0000-0000-0000-000000000011', @kanchenjunga, N'Kanchenjunga Base Camp Trek', 'kanchenjunga-base-camp-trek',
 1800, NULL, 12, 10, N'Moderate',
 N'<p>A remote-area trek to Pangpema, the north base camp of Kanchenjunga (8,586m), the world''s third-highest mountain. A recently extended road to Sekathum has shortened the classic approach, passing through Limbu villages and rhododendron forest into high alpine terrain.</p>',
 N'North base camp (Pangpema) beneath Kanchenjunga' + CHAR(13)+CHAR(10) + N'Remote, low-traffic restricted area' + CHAR(13)+CHAR(10) + N'Limbu and Rai village culture' + CHAR(13)+CHAR(10) + N'Ghunsa Sherpa village',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\kanchanjangha.jpg',
 N'Kanchenjunga Base Camp Trek — 12 Days', N'12-day Kanchenjunga North Base Camp trek with Cheerful Holiday.',
 0, 0, 1, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000012', @kanchenjunga, N'Kanchenjunga Circuit Trek', 'kanchenjunga-circuit-trek',
 3200, NULL, 22, 8, N'Challenging',
 N'<p>The full Kanchenjunga circuit, crossing the high Sele La pass to link both the north base camp (Pangpema) and south base camp (Oktang) in a single remote expedition-style trek, camping at altitude where teahouses are unavailable.</p>',
 N'Both north and south Kanchenjunga base camps' + CHAR(13)+CHAR(10) + N'Sele La high pass crossing (camping)' + CHAR(13)+CHAR(10) + N'One of the Himalaya''s most remote treks' + CHAR(13)+CHAR(10) + N'Diverse terrain from jungle to glacier',
 @trekIncluded, @trekExcluded, NULL, N'\media\travel\gallery\kanchenjunga-base-camp-trek.jpg',
 N'Kanchenjunga Circuit Trek — 22 Days', N'22-day full Kanchenjunga Circuit with Cheerful Holiday — a remote Himalayan expedition trek.',
 0, 0, 2, 1, GETDATE()),

-- ===== Kathmandu Valley & Culture =====
('B0000000-0000-0000-0000-000000000013', @kathmanduvalley, N'Cultural Heritage Tour', 'cultural-heritage-tour',
 480, NULL, 4, 16, N'Easy',
 N'<p>This cultural adventure takes you to Nepal''s most iconic and historically significant landmarks: Kathmandu Durbar Square, Pashupatinath Temple, Boudhanath Stupa, Swayambhunath (Monkey Temple), Bhaktapur and Patan Durbar Squares, Changu Narayan Temple, the Nagarkot sunrise viewpoint, and the sacred birthplace of the Buddha at Lumbini. Nepal''s blend of Hindu and Buddhist traditions is witnessed through rituals, architecture and daily life — including a possible blessing from the Living Goddess Kumari and a butter-lamp offering at the great stupas.</p>',
 N'Kathmandu, Patan and Bhaktapur Durbar Squares' + CHAR(13)+CHAR(10) + N'Pashupatinath, Boudhanath and Swayambhunath' + CHAR(13)+CHAR(10) + N'Sunrise over the Himalaya from Nagarkot' + CHAR(13)+CHAR(10) + N'Lumbini, birthplace of the Buddha',
 @tourIncluded, @tourExcluded,
 N'["\\media\\travel\\destinations\\pashupatinath-temple.webp","\\media\\travel\\destinations\\changu-narayan-temple.jpg","\\media\\travel\\destinations\\boudhanath-stupa.webp","\\media\\travel\\destinations\\lumbini.jpg"]',
 N'\media\travel\destinations\basantapur-durbar-square.jpg',
 N'Nepal Cultural Heritage Tour — 4 Days', N'4-day Kathmandu Valley UNESCO heritage tour with Cheerful Holiday, including Nagarkot and Lumbini.',
 1, 1, 1, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000014', @kathmanduvalley, N'Nagarkot to Changunarayan Day Hike', 'nagarkot-changunarayan-day-hike',
 65, NULL, 1, 16, N'Easy',
 N'<p>One of the best day hikes in the Kathmandu Valley: gentle downhill trails from the Nagarkot viewpoint through pine forest, terraced farmland and quiet Tamang villages, finishing at Changu Narayan — Nepal''s oldest functioning Hindu temple.</p>',
 N'Panoramic Himalayan views from Nagarkot' + CHAR(13)+CHAR(10) + N'Terraced hillsides and Tamang villages' + CHAR(13)+CHAR(10) + N'Finishes at Nepal''s oldest Hindu temple' + CHAR(13)+CHAR(10) + N'Easy, mostly downhill trail',
 @tourIncluded, @tourExcluded, NULL, N'\media\travel\destinations\nagarkot-hotel-view.jpg',
 N'Nagarkot to Changunarayan Day Hike', N'Easy day hike from Nagarkot to Changu Narayan Temple with Cheerful Holiday.',
 0, 0, 2, 1, GETDATE()),

('B0000000-0000-0000-0000-000000000015', @kathmanduvalley, N'Chandragiri Hattiban Day Hike', 'chandragiri-hattiban-day-hike',
 65, NULL, 1, 16, N'Easy',
 N'<p>One of the finest ridge walks in the region: a point-to-point trail along the southern rim of the Kathmandu Valley, blending cultural heritage with pristine forest wilderness, high-altitude ridgelines and front-row Himalayan views.</p>',
 N'Southern Kathmandu Valley ridge walk' + CHAR(13)+CHAR(10) + N'Dense forest canopy and mountain views' + CHAR(13)+CHAR(10) + N'Point-to-point trail, no backtracking' + CHAR(13)+CHAR(10) + N'Away from the busier valley trails',
 @tourIncluded, @tourExcluded, NULL, NULL,
 N'Chandragiri Hattiban Day Hike', N'Ridge-line day hike along the southern Kathmandu Valley rim with Cheerful Holiday.',
 0, 0, 3, 1, GETDATE()),

-- ===== Tibet =====
('B0000000-0000-0000-0000-000000000016', @tibet, N'Tibet Overland Tour', 'tibet-overland-tour',
 1950, NULL, 8, 16, N'Moderate',
 N'<p>An overland journey from the Nepal border to Lhasa via the north face of Everest. The route crosses the Tibetan plateau through Kerung, Saga and Lhatse to Everest Base Camp (Tibet side, 5,010m), then on to Shigatse and Gyantse before three days exploring Lhasa''s Potala Palace, Jokhang Temple and the Barkhor Circuit.</p>',
 N'Everest Base Camp from the Tibet (north) side' + CHAR(13)+CHAR(10) + N'Potala Palace and Jokhang Temple in Lhasa' + CHAR(13)+CHAR(10) + N'Overland crossing of the Tibetan plateau' + CHAR(13)+CHAR(10) + N'Shigatse and Gyantse monasteries',
 @tourIncluded, @tourExcluded,
 N'["\\media\\travel\\destinations\\tibet-qr.jpg","\\media\\travel\\gallery\\lhasa-potala-palace.jpg"]',
 N'\media\travel\destinations\mount-kailash-tibet.jpg',
 N'Tibet Overland Tour — 8 Days', N'8-day Kathmandu to Lhasa overland tour via Everest Base Camp with Cheerful Holiday.',
 1, 1, 1, 1, GETDATE()),

-- ===== Bhutan =====
('B0000000-0000-0000-0000-000000000017', @bhutan, N'Bhutan City Tour', 'bhutan-city-tour',
 2400, NULL, 8, 16, N'Easy',
 N'<p>A 7-night introduction to the Kingdom of Bhutan: Thimphu''s dzongs and giant Buddha statue, Punakha''s riverside fortress, the glacial Phobjikha (Gangtey) valley, and finally the cliffside Tiger''s Nest Monastery (Taktsang) above Paro at 3,120m.</p>',
 N'Tiger''s Nest Monastery (Taktsang) hike' + CHAR(13)+CHAR(10) + N'Punakha Dzong at the river confluence' + CHAR(13)+CHAR(10) + N'Phobjikha (Gangtey) glacial valley' + CHAR(13)+CHAR(10) + N'Thimphu''s giant Buddha Dordenma',
 @tourIncluded, @tourExcluded, NULL, N'\media\travel\destinations\bhutan-landscape.jpg',
 N'Bhutan City Tour — 8 Days', N'8-day, 7-night Bhutan city tour with Cheerful Holiday, including the Tiger''s Nest hike.',
 1, 1, 1, 1, GETDATE());
GO

/* ---------------- Itinerary Days ---------------- */
INSERT INTO TourItineraryDays (PackageID, DayNumber, Title, Description, Meals, Accommodation, Distance, Altitude, IsActive, AddedOn) VALUES
-- Annapurna Base Camp Trek (10 days)
('B0000000-0000-0000-0000-000000000001', 1, N'Kathmandu to Pokhara', N'Scenic drive or short flight from Kathmandu to the lakeside city of Pokhara, gateway to the Annapurna range.', N'Breakfast, Dinner', N'Hotel, Pokhara', N'200 km', N'822 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 2, N'Pokhara to Tikhedhunga', N'Drive to Nayapul and begin trekking along the Modi Khola through terraced farmland to the village of Tikhedhunga.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'1,540 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 3, N'Tikhedhunga to Ghorepani', N'A steep climb of stone steps through rhododendron forest to the ridge-top village of Ghorepani.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,860 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 4, N'Poon Hill Sunrise to Tadapani', N'Pre-dawn climb to Poon Hill for sunrise over the Annapurna and Dhaulagiri ranges, then trek on to Tadapani.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,630 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 5, N'Tadapani to Chhomrong', N'Descend through forest to the Kimrong Khola, then climb to Chhomrong, the last permanent village on the trail to ABC.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,170 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 6, N'Chhomrong to Himalaya', N'Descend and re-climb through bamboo and rhododendron forest into the Modi Khola gorge toward Himalaya village.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,920 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 7, N'Himalaya to Annapurna Base Camp', N'Trek past Machhapuchhre Base Camp into the Annapurna Sanctuary itself, reaching ABC as the surrounding peaks catch the evening light.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'4,130 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 8, N'ABC to Bamboo', N'Sunrise over the Sanctuary, then a long descent back through Himalaya and Dovan to Bamboo.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,310 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 9, N'Bamboo to Jhinu Danda', N'Descend via Chhomrong to Jhinu Danda, with time to relax in the natural hot springs beside the Modi Khola.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'1,780 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000001', 10, N'Jhinu Danda to Pokhara', N'Short trek to Nayapul and drive back to Pokhara for a well-earned rest.', N'Breakfast, Lunch', N'Hotel, Pokhara', N'3 hrs trek + drive', N'822 m', 1, GETDATE()),

-- Ghorepani Poon Hill Trek (5 days)
('B0000000-0000-0000-0000-000000000002', 1, N'Pokhara to Tikhedhunga', N'Drive to Nayapul and trek through Birethanti along the Modi Khola to Tikhedhunga.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'1,540 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000002', 2, N'Tikhedhunga to Ghorepani', N'Climb the long stone staircase through rhododendron and oak forest to Ghorepani.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,860 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000002', 3, N'Poon Hill Sunrise to Tadapani', N'Pre-dawn hike to Poon Hill (3,210m) for sunrise, then trek onward to Tadapani.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,630 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000002', 4, N'Tadapani to Ghandruk', N'Descend through rhododendron forest into the picturesque Gurung village of Ghandruk.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'1,940 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000002', 5, N'Ghandruk to Pokhara', N'Descend to Nayapul and drive back to Pokhara.', N'Breakfast, Lunch', N'Hotel, Pokhara', N'3 hrs trek + drive', N'822 m', 1, GETDATE()),

-- Mardi Himal Trek (8 days)
('B0000000-0000-0000-0000-000000000003', 1, N'Pokhara to Pothana', N'Drive to Kande and trek up through forest to Pothana on the Mardi ridge.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs trek', N'1,980 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 2, N'Pothana to Forest Camp', N'Follow the forested ridgeline, with occasional breaks in the canopy revealing Machhapuchhre ahead.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,550 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 3, N'Forest Camp to Low Camp', N'Continue climbing through rhododendron forest as the trees begin to thin.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'2,970 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 4, N'Low Camp to High Camp', N'Climb above the tree line onto open ridge, with Machhapuchhre and Mardi Himal now filling the skyline.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs trek', N'3,580 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 5, N'High Camp to View Point and Siding', N'Pre-dawn climb to the Mardi Himal viewpoint (4,500m) for close-range views, then descend to Siding village.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'4,500 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 6, N'Siding to Lumre, drive to Pokhara', N'Final descent through farmland to Lumre and drive back to Pokhara.', N'Breakfast, Lunch', N'Hotel, Pokhara', N'3 hrs trek + drive', N'822 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 7, N'Leisure Day in Pokhara', N'Free day beside Phewa Lake — a buffer day used only if needed for weather or trail conditions.', N'Breakfast', N'Hotel, Pokhara', N'-', N'822 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000003', 8, N'Pokhara to Kathmandu', N'Return drive or flight to Kathmandu.', N'Breakfast', N'-', N'200 km', N'1,400 m', 1, GETDATE()),

-- Thamdanda Trek (8 days, easy pace)
('B0000000-0000-0000-0000-000000000004', 1, N'Pokhara to Thamdanda', N'Short drive from Pokhara into the foothills, with an easy afternoon walk to the first village.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'2-3 hrs trek', N'1,600 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 2, N'Village to Village', N'Gentle walking between terraced farmland and forest trails, stopping at a local homestay.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'2-3 hrs trek', N'1,850 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 3, N'Forest and Farmland Trail', N'Easy trail through pine forest and mixed farmland with local village life along the way.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'2-3 hrs trek', N'2,100 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 4, N'Ridge Viewpoint Walk', N'A short climb to a ridge viewpoint with distant Annapurna and Dhaulagiri views, then down to the next village.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'2-3 hrs trek', N'2,450 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 5, N'Cultural Village Day', N'A lighter day exploring local Gurung culture, farming life and community activities.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'1-2 hrs trek', N'2,300 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 6, N'Descent Begins', N'Begin the gradual descent back toward the Pokhara valley through changing forest zones.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'2-3 hrs trek', N'2,000 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 7, N'Final Village Trail', N'Easy final trekking day through farmland back toward the road head.', N'Breakfast, Lunch, Dinner', N'Teahouse/Homestay', N'2-3 hrs trek', N'1,700 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000004', 8, N'Return to Pokhara', N'Short walk to the road head and drive back to Pokhara.', N'Breakfast, Lunch', N'Hotel, Pokhara', N'1 hr trek + drive', N'822 m', 1, GETDATE()),

-- Everest Base Camp Trek (14 days)
('B0000000-0000-0000-0000-000000000005', 1, N'Fly to Lukla, trek to Phakding', N'Dramatic mountain flight into Lukla (2,860m), then an easy afternoon trek down to Phakding.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs trek', N'2,610 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 2, N'Phakding to Namche Bazaar', N'Cross the Dudh Kosi on several suspension bridges and climb steeply into Sagarmatha National Park to Namche Bazaar.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'3,440 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 3, N'Acclimatization in Namche', N'Rest day with a hike up to the Everest View Hotel for a first glimpse of Everest, Lhotse and Ama Dablam.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs hike', N'3,880 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 4, N'Namche to Tengboche', N'Traverse high above the Dudh Kosi to Tengboche, home to the region''s most important monastery.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,870 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 5, N'Tengboche to Dingboche', N'Descend to Deboche and climb the Imja Khola valley into Dingboche, entering drier, high-alpine terrain.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,410 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 6, N'Acclimatization in Dingboche', N'Rest day with an optional hike up Nangkartshang Peak for panoramic views over the valley.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs hike', N'5,083 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 7, N'Dingboche to Lobuche', N'Trek past the Khumbu Glacier moraine and memorials to fallen climbers en route to Lobuche.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,940 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 8, N'Lobuche to Gorak Shep, visit EBC', N'Trek to Gorak Shep, then continue on to Everest Base Camp itself before returning to Gorak Shep for the night.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs trek', N'5,364 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 9, N'Kala Patthar Sunrise, descend to Pheriche', N'Pre-dawn climb to Kala Patthar for the best sunrise views of Everest, then a long descent to Pheriche.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs trek', N'5,545 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 10, N'Pheriche to Namche Bazaar', N'Descend back through Tengboche and the Dudh Kosi valley to Namche Bazaar.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'3,440 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 11, N'Namche to Lukla', N'Final descent following the Dudh Kosi back down to Lukla.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,860 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 12, N'Contingency Day', N'Buffer day held in reserve for Lukla flight delays, common due to mountain weather.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'-', N'2,860 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 13, N'Fly Lukla to Kathmandu', N'Scenic return flight to Kathmandu.', N'Breakfast', N'Hotel, Kathmandu', N'138 km flight', N'1,400 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000005', 14, N'Departure', N'Free day in Kathmandu or onward international departure.', N'Breakfast', N'-', N'-', N'1,400 m', 1, GETDATE()),

-- Tengboche Trek (7 days)
('B0000000-0000-0000-0000-000000000006', 1, N'Fly to Lukla, trek to Phakding', N'Mountain flight into Lukla, then an easy trek down to Phakding.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs trek', N'2,610 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000006', 2, N'Phakding to Namche Bazaar', N'Climb into Sagarmatha National Park to the Sherpa capital, Namche Bazaar.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'3,440 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000006', 3, N'Acclimatization in Namche', N'Rest day with a hike to the Everest View Hotel for first views of Everest and Ama Dablam.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs hike', N'3,880 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000006', 4, N'Namche to Tengboche', N'Trek high above the Dudh Kosi to Tengboche Monastery, the spiritual heart of the Khumbu.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,870 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000006', 5, N'Tengboche to Namche', N'Return trek back down to Namche Bazaar.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,440 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000006', 6, N'Namche to Lukla', N'Final descent following the Dudh Kosi valley back to Lukla.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,860 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000006', 7, N'Fly Lukla to Kathmandu', N'Scenic return flight to Kathmandu.', N'Breakfast', N'Hotel, Kathmandu', N'138 km flight', N'1,400 m', 1, GETDATE()),

-- Everest View Point Trek (5 days, express)
('B0000000-0000-0000-0000-000000000007', 1, N'Fly to Lukla, trek to Phakding', N'Mountain flight into Lukla, then trek to Phakding to begin acclimatizing.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs trek', N'2,610 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000007', 2, N'Phakding to Namche Bazaar', N'Climb steeply into Namche Bazaar, with a short acclimatization walk on arrival.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'3,440 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000007', 3, N'Namche to Dingboche', N'A long push via Tengboche into the drier high country at Dingboche.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs trek', N'4,410 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000007', 4, N'Dingboche to Kala Patthar Viewpoint', N'Early start climbing via Lobuche and Gorak Shep to the Kala Patthar viewpoint for close Everest views, then begin the descent.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'8-9 hrs trek', N'5,545 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000007', 5, N'Rapid Descent and Fly Out', N'Continue the descent toward Namche/Lukla; onward flight to Kathmandu is scheduled once back at Lukla.', N'Breakfast, Lunch', N'-', N'Full day trek + flight', N'2,860 m', 1, GETDATE()),

-- Tamang Heritage Trail (8 days)
('B0000000-0000-0000-0000-000000000008', 1, N'Kathmandu to Syabrubesi', N'Scenic drive along the Trishuli valley to the trailhead village of Syabrubesi.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs drive', N'1,467 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 2, N'Syabrubesi to Gatlang', N'Climb through forest into the traditional Tamang village of Gatlang, known for its wood-carved houses.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,238 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 3, N'Gatlang to Tatopani', N'Trek onward to Tatopani, named for its natural hot springs beside the trail.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,607 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 4, N'Tatopani to Nagthali/Thuman', N'Climb to the Nagthali viewpoint for Langtang and Ganesh Himal views before descending to Thuman.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,165 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 5, N'Thuman to Briddim', N'Traverse forested trails to the picturesque Tamang village of Briddim.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'2,229 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 6, N'Briddim to Lama Hotel', N'Descend to rejoin the main Langtang trail near Lama Hotel.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'2,470 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 7, N'Lama Hotel to Syabrubesi', N'Final descent back to Syabrubesi.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'4-5 hrs trek', N'1,467 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000008', 8, N'Syabrubesi to Kathmandu', N'Return drive to Kathmandu.', N'Breakfast', N'-', N'7-8 hrs drive', N'1,400 m', 1, GETDATE()),

-- Gosaikunda Circuit Trek (8 days)
('B0000000-0000-0000-0000-000000000009', 1, N'Kathmandu to Syabrubesi', N'Drive along the Trishuli valley to Syabrubesi, the gateway to Langtang National Park.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs drive', N'1,467 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 2, N'Syabrubesi to Lama Hotel', N'Follow the Langtang Khola through forest to Lama Hotel.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,470 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 3, N'Lama Hotel to Langtang Village', N'Continue up the valley, passing the site of the 2015 landslide, into Langtang Village.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'3,430 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 4, N'Langtang Village to Kyanjin Gompa', N'Short trek up the widening valley to Kyanjin Gompa, beneath Langtang Lirung.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'3-4 hrs trek', N'3,870 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 5, N'Acclimatization: Tserko Ri', N'Optional climb to the Tserko Ri viewpoint for a wide panorama of the Langtang Himal.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs hike', N'4,984 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 6, N'Kyanjin Gompa toward Gosaikunda', N'Cross high ridgeline terrain linking the Langtang valley to the Gosaikunda lakes.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs trek', N'4,380 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 7, N'Gosaikunda to Sing Gompa', N'Visit the sacred lake at dawn, then descend via Laurebina to Sing Gompa.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'3,330 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000009', 8, N'Sing Gompa to Dhunche, drive to Kathmandu', N'Final descent to Dhunche and drive back to Kathmandu.', N'Breakfast, Lunch', N'-', N'3 hrs trek + drive', N'1,400 m', 1, GETDATE()),

-- Gosaikunda Trek (5 days, direct route)
('B0000000-0000-0000-0000-000000000010', 1, N'Kathmandu to Dhunche', N'Drive along the Trishuli valley to Dhunche, the district headquarters for Langtang National Park.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs drive', N'1,982 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000010', 2, N'Dhunche to Sing Gompa', N'Climb through forest to Sing Gompa, home to a small monastery and cheese factory.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,330 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000010', 3, N'Sing Gompa to Gosaikunda', N'Climb above the tree line to the sacred alpine lakes of Gosaikunda.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,380 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000010', 4, N'Gosaikunda to Dhunche', N'Descend the same route back to Dhunche.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'1,982 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000010', 5, N'Dhunche to Kathmandu', N'Return drive to Kathmandu.', N'Breakfast', N'-', N'6-7 hrs drive', N'1,400 m', 1, GETDATE()),

-- Kanchenjunga Base Camp Trek (12 days)
('B0000000-0000-0000-0000-000000000011', 1, N'Kathmandu to Taplejung to Sekathum', N'Fly or drive to Taplejung, then continue by road to the trailhead at Sekathum.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'Flight/drive + drive', N'1,576 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 2, N'Sekathum to Amjilosa', N'Follow the Tamor Khola into rhododendron forest to the Rai village of Amjilosa.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,510 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 3, N'Amjilosa to Gyabla', N'Climb through dense forest, entering the restricted Kanchenjunga Conservation Area.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,730 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 4, N'Gyabla to Ghunsa', N'Trek into the Sherpa village of Ghunsa, the main staging point for the north base camp.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,595 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 5, N'Acclimatization in Ghunsa', N'Rest day with an optional short hike above the village to aid acclimatization.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'2-3 hrs hike', N'3,595 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 6, N'Ghunsa to Khambachen', N'Trek up the valley through juniper and birch forest to Khambachen.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,050 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 7, N'Khambachen to Lhonak', N'Continue up the valley beneath Jannu (Kumbhakarna) to the high camp at Lhonak.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,780 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 8, N'Lhonak to Pangpema and back', N'Trek to Pangpema, the north base camp, for a close view of Kanchenjunga''s north face, then return to Lhonak.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'5,143 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 9, N'Lhonak to Ghunsa', N'Descend back through Khambachen to Ghunsa.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs trek', N'3,595 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 10, N'Ghunsa to Amjilosa', N'Retrace the route down through Gyabla to Amjilosa.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,510 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 11, N'Amjilosa to Sekathum, drive to Taplejung', N'Final trekking day back to Sekathum, then drive to Taplejung.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek + drive', N'1,576 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000011', 12, N'Taplejung to Kathmandu', N'Fly or drive back to Kathmandu.', N'Breakfast', N'-', N'Flight/drive', N'1,400 m', 1, GETDATE()),

-- Kanchenjunga Circuit Trek (22 days)
('B0000000-0000-0000-0000-000000000012', 1, N'Kathmandu to Taplejung to Sekathum', N'Fly or drive to Taplejung, then continue by road to Sekathum.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'Flight/drive + drive', N'1,576 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 2, N'Sekathum to Amjilosa', N'Follow the Tamor Khola into forest to the Rai village of Amjilosa.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,510 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 3, N'Amjilosa to Gyabla', N'Climb through dense forest into the Kanchenjunga Conservation Area.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'2,730 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 4, N'Gyabla to Ghunsa', N'Trek into Ghunsa, the main staging village for both base camps.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'3,595 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 5, N'Acclimatization in Ghunsa', N'Rest day with a short acclimatization hike above the village.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'2-3 hrs hike', N'3,595 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 6, N'Ghunsa to Khambachen', N'Trek up-valley through juniper and birch forest to Khambachen.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,050 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 7, N'Khambachen to Lhonak', N'Continue beneath Jannu to the high camp at Lhonak.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'4,780 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 8, N'Lhonak to Pangpema (North Base Camp) and back', N'Visit the north base camp at Pangpema beneath Kanchenjunga''s north face, then return to Lhonak.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'5,143 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 9, N'Lhonak to Ghunsa', N'Descend back through Khambachen to Ghunsa.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'7-8 hrs trek', N'3,595 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 10, N'Ghunsa to Sele La Base Camp', N'Climb steeply out of Ghunsa toward the Sele La base camp, the gateway to the circuit''s high pass.', N'Breakfast, Lunch, Dinner', N'Tent Camp', N'5-6 hrs trek', N'4,290 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 11, N'Cross Sele La Pass to Cheram', N'Cross the Sele La (4,480m) and a series of smaller passes to reach Cheram, on the south side of the range.', N'Breakfast, Lunch, Dinner', N'Tent Camp', N'7-8 hrs trek', N'4,480 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 12, N'Cheram to Ramche, visit South Base Camp', N'Trek to Ramche and visit the Oktang viewpoint, the south base camp of Kanchenjunga.', N'Breakfast, Lunch, Dinner', N'Tent Camp', N'6-7 hrs trek', N'4,610 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 13, N'Ramche to Tortong', N'Begin the descent from the high country back toward the Simbua Khola valley.', N'Breakfast, Lunch, Dinner', N'Tent Camp', N'6-7 hrs trek', N'2,995 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 14, N'Tortong to Yamphudin', N'Continue descending through forest to the village of Yamphudin.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'2,080 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 15, N'Yamphudin to Khebang', N'Trek through mixed farmland and forest villages toward Khebang.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'6-7 hrs trek', N'1,910 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 16, N'Khebang to Khamdime', N'Final trekking day, descending toward the road head at Khamdime.', N'Breakfast, Lunch, Dinner', N'Teahouse', N'5-6 hrs trek', N'1,660 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 17, N'Drive to Bhadrapur/Ilam', N'Drive from the road head down to Bhadrapur or the tea gardens of Ilam.', N'Breakfast, Lunch, Dinner', N'Hotel', N'Full day drive', N'150 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 18, N'Contingency Day', N'Buffer day held in reserve for weather, trail conditions or transport delays.', N'Breakfast, Lunch, Dinner', N'Hotel', N'-', N'-', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 19, N'Fly or drive to Kathmandu', N'Return flight or drive from the eastern Terai back to Kathmandu.', N'Breakfast', N'Hotel, Kathmandu', N'Flight/drive', N'1,400 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 20, N'Leisure Day in Kathmandu', N'Free day to rest and explore Kathmandu after the expedition.', N'Breakfast', N'Hotel, Kathmandu', N'-', N'1,400 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 21, N'Contingency Day', N'Final buffer day held in reserve for the overall itinerary.', N'Breakfast', N'Hotel, Kathmandu', N'-', N'1,400 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000012', 22, N'Departure', N'Onward international departure from Kathmandu.', N'Breakfast', N'-', N'-', N'1,400 m', 1, GETDATE()),

-- Cultural Heritage Tour (4 days)
('B0000000-0000-0000-0000-000000000013', 1, N'Kathmandu Durbar Square & Temples', N'Explore Kathmandu Durbar Square (Basantapur), Pashupatinath Temple and the great stupas of Swayambhunath and Boudhanath.', N'Breakfast', N'Hotel, Kathmandu', N'City tour', N'1,400 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000013', 2, N'Patan & Bhaktapur Durbar Squares', N'Visit Patan Durbar Square for its Newari craftsmanship, then Bhaktapur Durbar Square and Changu Narayan, Nepal''s oldest Hindu temple.', N'Breakfast', N'Hotel, Kathmandu', N'City tour', N'1,400 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000013', 3, N'Nagarkot Sunrise', N'Drive up to Nagarkot for sunrise over the Himalaya, with views of up to 8 of Nepal''s mountain ranges.', N'Breakfast', N'Hotel, Nagarkot', N'32 km drive', N'2,195 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000013', 4, N'Lumbini, Birthplace of the Buddha', N'Full-day excursion to Lumbini, the sacred birthplace of Siddhartha Gautama and a major pilgrimage site.', N'Breakfast', N'-', N'Full day drive', N'150 m', 1, GETDATE()),

-- Tibet Overland Tour (8 days)
('B0000000-0000-0000-0000-000000000016', 1, N'Kathmandu to Kerung', N'Cross the Nepal-China border at Kerung/Gyirong and continue to the border town.', N'Breakfast, Lunch, Dinner', N'Hotel', N'Full day drive', N'2,700 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 2, N'Kerung to Lhatse via Saga', N'Drive across the Tibetan plateau via Saga toward Lhatse.', N'Breakfast, Lunch, Dinner', N'Hotel', N'Full day drive', N'4,000 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 3, N'Lhatse to Everest Base Camp (Tibet side)', N'Drive over the Pang La pass for a full panorama of the Himalaya, then on to Rongbuk and Everest Base Camp.', N'Breakfast, Lunch, Dinner', N'Guesthouse', N'Full day drive', N'5,010 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 4, N'EBC to Shigatse', N'Drive to Shigatse, Tibet''s second city, and visit Tashilhunpo Monastery.', N'Breakfast, Lunch, Dinner', N'Hotel', N'Full day drive', N'3,840 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 5, N'Shigatse to Gyantse to Lhasa', N'Visit the Kumbum Stupa at Gyantse before continuing to Lhasa via the turquoise Yamdrok Lake.', N'Breakfast, Lunch, Dinner', N'Hotel', N'Full day drive', N'3,650 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 6, N'Lhasa: Potala Palace & Jokhang Temple', N'Visit the Potala Palace, former residence of the Dalai Lamas, and the sacred Jokhang Temple.', N'Breakfast, Lunch, Dinner', N'Hotel', N'City tour', N'3,650 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 7, N'Lhasa: Sera Monastery & Barkhor Circuit', N'Watch the famous monk debates at Sera Monastery and walk the Barkhor pilgrim circuit.', N'Breakfast, Lunch, Dinner', N'Hotel', N'City tour', N'3,650 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000016', 8, N'Departure from Lhasa', N'Fly out from Lhasa Gonggar Airport.', N'Breakfast', N'-', N'-', N'3,650 m', 1, GETDATE()),

-- Bhutan City Tour (8 days / 7 nights)
('B0000000-0000-0000-0000-000000000017', 1, N'Arrive Paro, drive to Thimphu', N'Fly into Paro, one of the world''s most dramatic mountain airport approaches, then drive to the capital, Thimphu.', N'Breakfast, Lunch, Dinner', N'Hotel, Thimphu', N'1.5 hrs drive', N'2,320 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 2, N'Thimphu Sightseeing', N'Visit the giant Buddha Dordenma statue, Tashichho Dzong and the National Memorial Chorten.', N'Breakfast, Lunch, Dinner', N'Hotel, Thimphu', N'City tour', N'2,320 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 3, N'Thimphu to Punakha', N'Cross the Dochula Pass (3,100m) to Punakha, visiting its riverside dzong at the confluence of two rivers.', N'Breakfast, Lunch, Dinner', N'Hotel, Punakha', N'3 hrs drive', N'1,240 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 4, N'Punakha to Gangtey (Phobjikha Valley)', N'Drive to the glacial Phobjikha Valley, winter home of the rare black-necked crane.', N'Breakfast, Lunch, Dinner', N'Hotel, Gangtey', N'3 hrs drive', N'2,900 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 5, N'Gangtey back to Paro', N'Return drive to Paro via Thimphu.', N'Breakfast, Lunch, Dinner', N'Hotel, Paro', N'5-6 hrs drive', N'2,200 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 6, N'Tiger''s Nest Monastery Hike', N'Hike to the cliffside Taktsang (Tiger''s Nest) Monastery, perched at 3,120m above the Paro valley.', N'Breakfast, Lunch, Dinner', N'Hotel, Paro', N'5-6 hrs hike', N'3,120 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 7, N'Paro Leisure / Chele La Pass', N'Optional day trip to Chele La Pass, Bhutan''s highest motorable road, or a leisure day in Paro town.', N'Breakfast, Lunch, Dinner', N'Hotel, Paro', N'Half day drive', N'3,988 m', 1, GETDATE()),
('B0000000-0000-0000-0000-000000000017', 8, N'Departure from Paro', N'Fly out from Paro International Airport.', N'Breakfast', N'-', N'-', N'2,200 m', 1, GETDATE());
GO

/* ---------------- Hero Banners (real homepage copy) ---------------- */
INSERT INTO HeroBanners (Title, Subtitle, BackgroundImage, CtaText, CtaUrl, DisplayOrder, IsActive, AddedOn)
VALUES
(N'Top Tours to Spark Your Wanderlust',
 N'Explore our curated selection of must-visit destinations, complete with unbeatable prices, detailed itineraries and unforgettable experiences. Your next adventure starts here!',
 N'\media\travel\gallery\kanchanjangha.jpg', N'Explore Tours', '/tours', 1, 1, GETDATE()),
(N'Namaste and Welcome to Nepal',
 N'Home to eight of the world''s ten highest peaks and seven UNESCO World Heritage Sites — discover the Land of the Majestic Himalayas with a local team trekking since 2002.',
 N'\media\travel\gallery\fewa-lake-background-scaled.jpg', N'Explore Destinations', '/destinations', 2, 1, GETDATE());
GO

/* ---------------- Gallery (real photography from cheerfulholiday.com) ---------------- */
IF COL_LENGTH('dbo.Gallery', 'Category') IS NOT NULL
BEGIN
    DELETE FROM Gallery WHERE GalleryName LIKE 'CH Live Site:%';

    INSERT INTO Gallery (GalleryID, GalleryName, CoverImage, Image, IsVideo, Category, IsFeatured, DisplayOrder, IsActive, AddedOn)
    VALUES
    (NEWID(), N'CH Live Site: Group Travel', N'\media\travel\gallery\group-photo-national-flags.jpg', N'\media\travel\gallery\group-photo-national-flags.jpg', 0, N'Trekking', 1, 1, 1, GETDATE()),
    (NEWID(), N'CH Live Site: On the Way to Ghandruk', N'\media\travel\gallery\on-the-way-to-ghandruk.jpg', N'\media\travel\gallery\on-the-way-to-ghandruk.jpg', 0, N'Trekking', 1, 2, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Fewa Lake, Pokhara', N'\media\travel\gallery\fewa-lake-background-scaled.jpg', N'\media\travel\gallery\fewa-lake-background-scaled.jpg', 0, N'Trekking', 1, 3, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Hotel Milan, Ghandruk', N'\media\travel\gallery\hotel-milan-ghandruk.jpg', N'\media\travel\gallery\hotel-milan-ghandruk.jpg', 0, N'Trekking', 0, 4, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Himalayan Trail', N'\media\travel\gallery\dsc-6359.jpg', N'\media\travel\gallery\dsc-6359.jpg', 0, N'Trekking', 0, 5, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Mountain Trail Views', N'\media\travel\gallery\2008-02-03-scaled.jpg', N'\media\travel\gallery\2008-02-03-scaled.jpg', 0, N'Trekking', 0, 6, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Kanchenjunga Range', N'\media\travel\gallery\kanchanjangha.jpg', N'\media\travel\gallery\kanchanjangha.jpg', 0, N'Trekking', 1, 7, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Kanchenjunga Base Camp', N'\media\travel\gallery\kanchenjunga-base-camp-trek.jpg', N'\media\travel\gallery\kanchenjunga-base-camp-trek.jpg', 0, N'Trekking', 0, 8, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Trekkers on the Ridge, Gokyo', N'\media\travel\gallery\trekkers-ridge-gokyo.webp', N'\media\travel\gallery\trekkers-ridge-gokyo.webp', 0, N'Trekking', 0, 9, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Annapurna Backdrop', N'\media\travel\gallery\annapurna-background.jpg', N'\media\travel\gallery\annapurna-background.jpg', 0, N'Trekking', 0, 10, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Team on the Trail', N'\media\travel\gallery\team-whatsapp-photo.jpeg', N'\media\travel\gallery\team-whatsapp-photo.jpeg', 0, N'Trekking', 0, 11, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Basantapur Durbar Square', N'\media\travel\destinations\basantapur-durbar-square.jpg', N'\media\travel\destinations\basantapur-durbar-square.jpg', 0, N'Culture', 1, 12, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Pashupatinath Temple', N'\media\travel\destinations\pashupatinath-temple.webp', N'\media\travel\destinations\pashupatinath-temple.webp', 0, N'Culture', 0, 13, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Changu Narayan Temple', N'\media\travel\destinations\changu-narayan-temple.jpg', N'\media\travel\destinations\changu-narayan-temple.jpg', 0, N'Culture', 0, 14, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Boudhanath Stupa', N'\media\travel\destinations\boudhanath-stupa.webp', N'\media\travel\destinations\boudhanath-stupa.webp', 0, N'Culture', 0, 15, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Lumbini', N'\media\travel\destinations\lumbini.jpg', N'\media\travel\destinations\lumbini.jpg', 0, N'Culture', 0, 16, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Nagarkot Sunrise Views', N'\media\travel\destinations\nagarkot-hotel-view.jpg', N'\media\travel\destinations\nagarkot-hotel-view.jpg', 0, N'Culture', 0, 17, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Mount Kailash, Tibet', N'\media\travel\destinations\mount-kailash-tibet.jpg', N'\media\travel\destinations\mount-kailash-tibet.jpg', 0, N'Tibet', 1, 18, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Tibetan Plateau', N'\media\travel\destinations\tibet-hero-qq.jpg', N'\media\travel\destinations\tibet-hero-qq.jpg', 0, N'Tibet', 0, 19, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Tibet Landscape', N'\media\travel\destinations\tibet-qr.jpg', N'\media\travel\destinations\tibet-qr.jpg', 0, N'Tibet', 0, 20, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Potala Palace, Lhasa', N'\media\travel\gallery\lhasa-potala-palace.jpg', N'\media\travel\gallery\lhasa-potala-palace.jpg', 0, N'Tibet', 1, 21, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Buddha Statues, Bhutan', N'\media\travel\destinations\buddha-statues-bhutan.jpg', N'\media\travel\destinations\buddha-statues-bhutan.jpg', 0, N'Bhutan', 1, 22, 1, GETDATE()),
    (NEWID(), N'CH Live Site: Bhutan Landscape', N'\media\travel\destinations\bhutan-landscape.jpg', N'\media\travel\destinations\bhutan-landscape.jpg', 0, N'Bhutan', 0, 23, 1, GETDATE()),
    (NEWID(), N'CH Live Site: China', N'\media\travel\gallery\china-main.jpeg', N'\media\travel\gallery\china-main.jpeg', 0, N'China', 1, 24, 1, GETDATE()),
    (NEWID(), N'CH Live Site: China Landmarks I', N'\media\travel\gallery\china-1.jpg', N'\media\travel\gallery\china-1.jpg', 0, N'China', 0, 25, 1, GETDATE()),
    (NEWID(), N'CH Live Site: China Landmarks II', N'\media\travel\gallery\china-2.png', N'\media\travel\gallery\china-2.png', 0, N'China', 0, 26, 1, GETDATE()),
    (NEWID(), N'CH Live Site: China Landmarks III', N'\media\travel\gallery\china-3.jpg', N'\media\travel\gallery\china-3.jpg', 0, N'China', 0, 27, 1, GETDATE());
END
GO

/* ---------------- Travel Information: Risk Assessments (real text) ---------------- */
IF NOT EXISTS (SELECT 1 FROM TravelInformation WHERE Slug = 'risk-assessments')
    INSERT INTO TravelInformation (Title, Slug, Category, Icon, Summary, Content, DisplayOrder, IsActive, AddedOn)
    VALUES (N'Risk Assessments', 'risk-assessments', N'TravelTips', N'fa fa-shield',
            N'Comprehensive risk assessment reports available for groups, schools and corporate travel.',
            N'<p>Cheerful Holiday undertakes a comprehensive risk assessment report for all activities undertaken by colleges, schools, overseas tour operators, corporate business houses and any other organisations for which it is considered necessary. Contact our team to request a risk assessment ahead of your group''s trip.</p>',
            5, 1, GETDATE());
GO

/* ---------------- Site settings: real logo + map ---------------- */
UPDATE AppSettings
SET Settings = JSON_MODIFY(
    JSON_MODIFY(Settings, '$.Logo', '/media/travel/brand/logo.png'),
    '$.WebsiteName', 'Cheerful Holiday')
WHERE SettingName = 'site info';
GO

UPDATE AppSettings
SET Settings = JSON_MODIFY(Settings, '$.MapEmbed', 'https://maps.google.com/maps?q=Cheerful%20Holiday&t=m&z=15&output=embed&iwloc=near')
WHERE SettingName = 'TravelSiteSettings';
GO
