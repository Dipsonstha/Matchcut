/* Rebrand admin panel site settings from the college template defaults to Cheerful Holiday.
   Leaves Logo/SignatureImage/UniversityLogo file paths untouched — replace those via
   Admin > Site Info once real brand assets are available. */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO

UPDATE AppSettings
SET Settings = JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
    JSON_MODIFY(
        Settings,
        '$.WebsiteName', 'Cheerful Holiday'),
        '$.Description', 'Guiding travellers through the Himalayas since 2002 — treks, tours and expeditions across Nepal, Tibet, Bhutan and beyond.'),
        '$.Email', 'koneyschts@gmail.com'),
        '$.PhoneNumber', '+977-1-4511953'),
        '$.Location', '110 Newplaza Rd., Putalisadak'),
        '$.City', 'Kathmandu'),
        '$.Country', 'Nepal'),
        '$.Facebook', 'https://www.facebook.com/cheerfulholiday'),
        '$.Instagram', 'https://www.instagram.com/cheerfulholiday'),
        '$.Whatsapp', 'https://wa.me/9779851031953')
WHERE SettingName = 'site info';
GO
