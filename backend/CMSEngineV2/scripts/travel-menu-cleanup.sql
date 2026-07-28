/* Remove admin menu entries that point to college-only controllers/actions removed
   during the travel-site conversion. Deleting (not soft-deleting) because
   usp_AppMenu_GetAllMenu selects every row regardless of IsActive, so an IsActive
   flag alone would not hide these from the admin sidebar. No FK constraints touch
   AppMenu, and menu rows carry no business data - safe to remove outright; they can
   be re-added via Admin > Menu Management if ever needed.
   Also reparents the still-working "Contact Us List" out of the dead
   "Enquiry & Application" branch before that branch is removed. */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO

-- Move the still-functional Contact Us inbox under Administration.
UPDATE AppMenu
SET ParentID = '3DAFBD49-1101-4884-ABEA-3C6FD416F56C'
WHERE MenuID = '72B8DA5D-F070-426F-9210-C91E4229ACA8';

-- Remove dead parents and their children (routes no longer exist).
DELETE FROM AppMenu
WHERE MenuID IN (
    '8EC52AB4-70C6-4881-A2FE-7DA3A56F0AE5', -- Program Fee & Admission
    '1C43DA52-3259-481A-9D44-3E16E40BDBB8', -- Program List
    '79C5643D-E11F-41E5-B199-6BD77EB9FB15', -- Academic Management (parent)
    'F8FA02CF-0A0C-42F9-919E-65B5180D2924', -- Schedule List (under Enquiry & Application)
    '3BE96B6B-B1A8-4500-A022-D052C48CE477', -- Online Apply List
    '3EB4CD0D-6A71-4158-A229-F01037C0F9A2', -- Enquiry & Application (parent, now empty)
    '84BAAA65-371C-4480-BF9D-789CFD8037DC', -- Student List
    '117F53BC-04EF-4E51-80F6-852E222F5D48', -- Download List
    '27F94490-705A-4C93-B6EA-F996A831F8A2', -- Placement Partner List
    '6C4F2ACC-C22C-457A-89FC-4696D88D0DF4', -- Publication List
    '7152C80A-5A59-4CD7-84E5-9E747783786F', -- Student Club List
    'FE4DDA33-1F33-4CBF-9426-A5B93FC5CE76', -- Job Placement Success Stories
    'C288D169-849D-4EB3-AADF-7A2A7F308B21', -- Facilities List
    'A80DD4F3-6982-425C-A606-3877EB50BEE3', -- Extra Co-Curricular list
    '7E90C6B0-D39A-4CAF-904D-20D4354F1656', -- Schedule (pre-existing orphaned entry)
    '3D5DE6EA-2610-4B92-BDCD-E7507CC2ABE7', -- Application List (pre-existing orphaned entry)
    '37DD48CF-A446-4657-B973-41C51004AACB'  -- test child (pre-existing debug leftover)
);
GO
