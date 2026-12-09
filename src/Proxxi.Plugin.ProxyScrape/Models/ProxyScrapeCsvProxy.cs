using CsvHelper;

namespace Proxxi.Plugin.ProxyScrape.Models;

[CsvRecord]
public partial class ProxyScrapeCsvProxy
{
    [CsvColumn("alive")]
    public bool Alive { get; init; }

    [CsvColumn("ip")]
    public required string Ip { get; init; }

    [CsvColumn("port")]
    public required int Port { get; init; }

    [CsvColumn("protocol")]
    public required string Protocol { get; init; }

    [CsvColumn("ssl")]
    public bool Ssl { get; init; }
}