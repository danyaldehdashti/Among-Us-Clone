using MongoDB.Driver;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    class MongoCRUD
    {
        public static IMongoDatabase db;

        public static void ConnectToDatabase(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
        }

        public static void InsertRecord<T>(string table, T record)
        {
            var collection = db.GetCollection<T>(table);
            collection.InsertOne(record);
            
        }
        public static List<T> LoadAllRecords<T>(string table)
        {
            var collection = db.GetCollection<T>(table);
            var filter = Builders<T>.Filter.Empty;
            return collection.Find(filter).ToList();
        }
        public static T LoadRecordByUser<T>(string table, string userName)
        {
            var collection = db.GetCollection<T>(table);

            var filter = Builders<T>.Filter.Eq("Username", userName);

            return collection.Find(filter).FirstOrDefault();
        }
        public static T LoadRecordByEmail<T>(string table, string email)
        {
            var collection = db.GetCollection<T>(table);

            var filter = Builders<T>.Filter.Eq("Email", email);

            return collection.Find(filter).FirstOrDefault();
        }
        public static ReplaceOneResult UpsertRecord<T>(string table, Guid guid, T record)
        {
            var collection = db.GetCollection<T>(table);

            var result = collection.ReplaceOne(new BsonDocument("_id", guid), record, new ReplaceOptions { IsUpsert = true });
            return result;
        }
        public static DeleteResult DeleteUser<T>(string table, string userName)
        {
            var collection = db.GetCollection<T>(table);
            var filter = Builders<T>.Filter.Eq("Username", userName);
            var result = collection.DeleteOne(filter);
            return result;
        }
        public static DeleteResult DeleteRecord<T>(string table, Guid guid)
        {
            var collection = db.GetCollection<T>(table);

            var filter = Builders<T>.Filter.Eq("_id", guid);
            var result = collection.DeleteOne(filter);
            return result;
        }
        public static DeleteResult DeleteAllRecords<T>(string table)
        {
            var collection = db.GetCollection<T>(table);
            var filter = Builders<T>.Filter.Empty;
            var deleteResult = collection.DeleteMany(filter);
            return deleteResult;
        }
        public static void DumpList<T>(string table, List<T> listOfItems)
        {
            var collection = db.GetCollection<T>(table);
            collection.InsertMany(listOfItems);
        }
    }
}
