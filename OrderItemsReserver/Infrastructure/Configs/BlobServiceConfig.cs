using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderItemsReserver.Infrastructure.Configs;
public class BlobServiceConfig
{
    public int RetryCount { get; set; }
    public string? ContainerName { get; set; }
}
