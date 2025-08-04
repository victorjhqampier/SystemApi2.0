using MongoDB.Bson;

namespace MongoInfrastructure;

internal class AggregationPipelineQueryBuilder
{
    private readonly List<BsonDocument> pipeline;

    public AggregationPipelineQueryBuilder()
    {
        pipeline = new List<BsonDocument>();
    }

    public AggregationPipelineQueryBuilder Match(BsonDocument filter)
    {
        pipeline.Add(new BsonDocument("$match", filter));
        return this;
    }

    public AggregationPipelineQueryBuilder Lookup(string joinWith, string foreignKey, string localKey, string asResult)
    {
        var lookup = new BsonDocument
        {
            { "from", joinWith },
            { "localField", localKey },
            { "foreignField", foreignKey },
            { "as", asResult }
        };
        pipeline.Add(new BsonDocument("$lookup", lookup));
        return this;
    }

    public AggregationPipelineQueryBuilder Unwind(string field)
    {
        pipeline.Add(new BsonDocument("$unwind", $"${field}"));
        return this;
    }

    public AggregationPipelineQueryBuilder Group(BsonDocument groupDefinition)
    {
        pipeline.Add(new BsonDocument("$group", groupDefinition));
        return this;
    }

    public AggregationPipelineQueryBuilder Sort(BsonDocument sortDefinition)
    {
        pipeline.Add(new BsonDocument("$sort", sortDefinition));
        return this;
    }

    public AggregationPipelineQueryBuilder Project(BsonDocument projection)
    {
        pipeline.Add(new BsonDocument("$project", projection));
        return this;
    }

    public AggregationPipelineQueryBuilder Select(BsonDocument projection)
    {
        pipeline.Add(new BsonDocument("$project", projection));
        return this;
    }

    public AggregationPipelineQueryBuilder Skip(int offset)
    {
        pipeline.Add(new BsonDocument("$skip", offset));
        return this;
    }

    public AggregationPipelineQueryBuilder Limit(int limit)
    {
        pipeline.Add(new BsonDocument("$limit", limit));
        return this;
    }

    public AggregationPipelineQueryBuilder Count(string field)
    {
        pipeline.Add(new BsonDocument("$count", field));
        return this;
    }

    public List<BsonDocument> Build()
    {
        return pipeline;
    }
}
