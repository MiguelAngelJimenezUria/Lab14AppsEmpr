using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lab10appsempr.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Domain.Entities;

[Table("responses")]
public partial class Response
{
    [Key]
    [Column("response_id")]
    public Guid ResponseId { get; set; }

    [Column("ticket_id")]
    public Guid TicketId { get; set; }

    [Column("responder_id")]
    public Guid ResponderId { get; set; }

    [Column("message")]
    public string Message { get; set; } = null!;

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("ResponderId")]
    [InverseProperty("Responses")]
    public virtual User Responder { get; set; } = null!;

    [ForeignKey("TicketId")]
    [InverseProperty("Responses")]
    public virtual Ticket Ticket { get; set; } = null!;
}
