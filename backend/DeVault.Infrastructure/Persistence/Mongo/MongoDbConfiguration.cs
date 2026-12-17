using DeVault.Domain.Documents;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;

namespace DeVault.Infrastructure.Persistence.Mongo
{
    internal static class MongoDbConfiguration
    {
        private static readonly Lock _lock = new ();
        private static bool _isConfigured;

        public static void Configure()
        {
            if (_isConfigured) return;

            lock (_lock)
            {
                if ( _isConfigured ) return;

                BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

                var conventionPack = new ConventionPack
                {
                    new CamelCaseElementNameConvention(),
                    new IgnoreExtraElementsConvention(true)
                };

                ConventionRegistry.Register(
                    "DeVaultConventions",
                    conventionPack,
                    type => type.Namespace?.StartsWith("DeVault.Domain") == true);

                BsonClassMap.TryRegisterClassMap<NoteContent>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdMember(x => x.NoteId);
                    cm.SetIgnoreExtraElements(true);
                });

                _isConfigured = true;
            }
        }
    }
}
