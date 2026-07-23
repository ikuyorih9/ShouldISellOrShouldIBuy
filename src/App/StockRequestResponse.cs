class StockRequestResponse {
    public StockResult[] results {get; set;} = [];
    public string requestedAt {get; set;} = "";
    public int took {get; set;}
}

class StockResult {
    public string requestedSymbol {get; set;} = "";
    public string symbol {get; set;} = "";
    public bool changed {get; set;}
    public StockData data {get; set;} = new StockData();
}

class StockData {
    public string shortName { get; set; } = "";
    public string longName { get; set; } = "";
    public string currency { get; set; }
    public float regularMarketPrice { get; set; }
    public float regularMarketDayHigh { get; set; }
    public float regularMarketDayLow { get; set; }
    public string regularMarketDayRange { get; set; } = "";
    public float regularMarketChange { get; set; }
    public float regularMarketChangePercent { get; set; }
    public string regularMarketTime { get; set; } = "";
    public long marketCap { get; set; }
    public int regularMarketVolume { get; set; }
    public float regularMarketPreviousClose { get; set; }
    public float regularMarketOpen { get; set; }
    public string fiftyTwoWeekRange { get; set; } = "";
    public float fiftyTwoWeekLow { get; set; }
    public float fiftyTwoWeekHigh { get; set; }
    public string logourl { get; set; } = "";
}