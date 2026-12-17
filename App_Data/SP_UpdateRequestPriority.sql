-- =============================================
-- Author:      TSD
-- Create date: 2024
-- Description: Update the priority of a request ticket and log the change
-- =============================================

IF OBJECT_ID('dbo.SP_UpdateRequestPriority', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_UpdateRequestPriority;
GO

CREATE PROCEDURE [dbo].[SP_UpdateRequestPriority]
(
    @TicketId   BIGINT,
    @PriorityId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate ticket exists
    IF NOT EXISTS (SELECT 1 FROM TSD_RequestTicket WHERE TicketId = @TicketId)
    BEGIN
        SELECT 0 AS Result;
        RETURN;
    END

    -- Update PriorityId on the ticket
    UPDATE TSD_RequestTicket
    SET    PriorityId   = @PriorityId,
           ModifiedDate = GETDATE()
    WHERE  TicketId = @TicketId;

    -- Log the activity
    INSERT INTO TSD_ActivityLog
    (
        TicketId,
        LogDescription,
        LogDate,
        ActionBy
    )
    VALUES
    (
        @TicketId,
        'Priority changed to PriorityId: ' + CAST(@PriorityId AS NVARCHAR(10)),
        GETDATE(),
        'System'
    );

    -- Return affected rows count as success indicator
    SELECT @@ROWCOUNT AS Result;
END
GO
