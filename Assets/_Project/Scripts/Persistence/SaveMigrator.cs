namespace TheQuietCurator.Persistence
{
    public static class SaveMigrator
    {
        public static SaveDataDto MigrateToCurrent(SaveDataDto data)
        {
            if (data == null)
            {
                return SaveValidator.CreateDefault();
            }

            if (data.schemaVersion <= 0)
            {
                data.schemaVersion = 1;
            }

            // Future migrations (e.g., 1 -> 2) plug in sequentially here.
            data.schemaVersion = SaveDataDto.CurrentSchemaVersion;
            return SaveValidator.ValidateAndSanitize(data);
        }
    }
}
