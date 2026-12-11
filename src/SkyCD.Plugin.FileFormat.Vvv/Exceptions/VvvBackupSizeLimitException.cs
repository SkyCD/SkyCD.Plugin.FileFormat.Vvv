namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvBackupSizeLimitException()
    : VvvBackupLimitExceededException("the backup is larger than 4 GiB");
