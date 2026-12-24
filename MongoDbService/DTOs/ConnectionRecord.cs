using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbService.DTOs
{
	public sealed class ConnectionRecord
	{
		[BsonId]
		public required string Id { get; init; }
		public required string EnvironmentMachineName { get; init; }
		/// <summary>
		/// Stored as a document with a date inside, which the TTL index and queries address. Pinned, so an
		/// application changing the driver's default format does not silently stop expiry.
		/// </summary>
		[BsonRepresentation(BsonType.Document)]
		public required DateTimeOffset ConnectionDateTimeOffset { get; init; }
	}
}
