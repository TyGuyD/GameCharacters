using NLog;
string path = Directory.GetCurrentDirectory() + "//NLog.config";
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Nlog is working");