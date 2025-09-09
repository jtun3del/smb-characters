using NLog;

string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

// log sample messages
logger.Trace("sample trace message");
