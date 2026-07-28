/* Travel CMS admin menu entries (idempotent). */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO

DECLARE @travelParent uniqueidentifier = 'A1000000-0000-0000-0000-000000000001';
DECLARE @leadsParent  uniqueidentifier = 'A1000000-0000-0000-0000-000000000002';
DECLARE @empty        uniqueidentifier = '00000000-0000-0000-0000-000000000000';

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuID = @travelParent)
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (@travelParent, 'fa fa-plane', 'javascript:void(0);', 'Travel CMS', 1, @empty, 2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuID = @leadsParent)
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (@leadsParent, 'fa fa-inbox', 'javascript:void(0);', 'Bookings & Leads', 1, @empty, 3, 1, GETDATE());

/* Children of Travel CMS */
IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/herobannerlist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-image', '/travel/herobannerlist', 'Hero Banners', 2, @travelParent, 1, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/destinationlist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-map-marker', '/travel/destinationlist', 'Destinations', 2, @travelParent, 2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/packagelist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-suitcase', '/travel/packagelist', 'Tour Packages', 2, @travelParent, 3, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/testimoniallist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-star', '/travel/testimoniallist', 'Testimonials', 2, @travelParent, 4, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/travelinfolist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-info-circle', '/travel/travelinfolist', 'Travel Information', 2, @travelParent, 5, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/faqlist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-question-circle', '/travel/faqlist', 'FAQs', 2, @travelParent, 6, 1, GETDATE());

/* Children of Bookings & Leads */
IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/bookinglist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-calendar-check-o', '/travel/bookinglist', 'Tour Bookings', 2, @leadsParent, 1, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/inquirylist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-envelope', '/travel/inquirylist', 'Inquiries', 2, @leadsParent, 2, 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM AppMenu WHERE MenuUrl = '/travel/subscriberlist')
    INSERT INTO AppMenu (MenuID, MenuIcon, MenuUrl, MenuName, MenuType, ParentID, OrderID, IsActive, AddedOn)
    VALUES (NEWID(), 'fa fa-newspaper-o', '/travel/subscriberlist', 'Newsletter Subscribers', 2, @leadsParent, 3, 1, GETDATE());
GO
