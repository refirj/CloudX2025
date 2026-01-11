using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderItemsReserver.Application.DTOs;
public record EmailTemplate
{
    public string? ToAddress { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
}
