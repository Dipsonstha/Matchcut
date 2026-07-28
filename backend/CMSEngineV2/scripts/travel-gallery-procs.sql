/* Extend gallery stored procedures with Category + VideoLink (idempotent ALTERs). */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO
ALTER PROCEDURE [dbo].[usp_Gallery_Insert](
    @GalleryName NVARCHAR(255),
    @CoverImage NVARCHAR(500) = NULL,
    @Image NVARCHAR(MAX) = NULL,
    @DeleteImg NVARCHAR(MAX) = NULL,
    @IsActive BIT = 1,
    @IsVideo BIT,
    @AddedBy UNIQUEIDENTIFIER,
    @Category NVARCHAR(100) = NULL,
    @VideoLink NVARCHAR(500) = NULL
)
AS
BEGIN
    INSERT INTO Gallery(GalleryName, CoverImage, Image, DeleteImg, IsActive, IsVideo, Category, VideoLink, AddedOn, AddedBy)
    VALUES(@GalleryName, @CoverImage, @Image, @DeleteImg, @IsActive, @IsVideo, @Category, @VideoLink, GETDATE(), @AddedBy);

    SELECT SCOPE_IDENTITY() AS GalleryID;
END
GO
ALTER PROCEDURE [dbo].[usp_Gallery_Update](
    @GalleryID UNIQUEIDENTIFIER,
    @GalleryName NVARCHAR(255),
    @CoverImage NVARCHAR(500) = NULL,
    @Image NVARCHAR(MAX) = NULL,
    @DeleteImg NVARCHAR(MAX) = NULL,
    @IsActive BIT,
    @IsVideo BIT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Category NVARCHAR(100) = NULL,
    @VideoLink NVARCHAR(500) = NULL
)
AS
BEGIN
    UPDATE Gallery
    SET
        GalleryName = @GalleryName,
        CoverImage = @CoverImage,
        Image = @Image,
        DeleteImg = @DeleteImg,
        IsActive = @IsActive,
        IsVideo = @IsVideo,
        Category = @Category,
        VideoLink = @VideoLink,
        UpdatedOn = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE
        GalleryID = @GalleryID;

    SELECT @GalleryID AS GalleryID;
END
GO
