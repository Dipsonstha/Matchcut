/* =====================================================================
   Adds usp_AppUser_UpdatePhoto - the one AppUser write path that didn't
   already exist (usp_AppUser_Update / usp_AppUser_UpdatePassword do not
   touch SmallPhoto/MediumPhoto). Mirrors usp_AppUser_UpdatePassword's
   exact shape/style. Idempotent: safe to run multiple times.
   ===================================================================== */
USE [matchcut];
GO
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.usp_AppUser_UpdatePhoto', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_AppUser_UpdatePhoto;
GO

CREATE PROC [dbo].[usp_AppUser_UpdatePhoto]
(
    @UserId       UNIQUEIDENTIFIER,
    @SmallPhoto   NVARCHAR(500),
    @MediumPhoto  NVARCHAR(500),
    @UpdatedBy    UNIQUEIDENTIFIER,
    @UpdatedOn    DATETIME2
)
AS
SET NOCOUNT ON
    BEGIN
        UPDATE AppUser SET
        SmallPhoto = @SmallPhoto,
        MediumPhoto = @MediumPhoto,
        UpdatedBy = @UpdatedBy,
        UpdatedOn = @UpdatedOn
        WHERE UserID = @UserId

        select 1 as Success
    END
SET NOCOUNT OFF
GO
