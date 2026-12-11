namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvBackupRowLimitException()
    : VvvBackupLimitExceededException("the backup contains more than 2,000,000 catalog rows");
