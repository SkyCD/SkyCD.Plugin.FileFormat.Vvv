namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvBackupNodeLimitException()
    : VvvBackupLimitExceededException("the backup maps to more than 2,000,000 catalog nodes");
