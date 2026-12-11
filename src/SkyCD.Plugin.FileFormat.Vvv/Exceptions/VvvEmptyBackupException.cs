namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvEmptyBackupException()
    : VvvBackupMalformedException("the backup stream is empty");
