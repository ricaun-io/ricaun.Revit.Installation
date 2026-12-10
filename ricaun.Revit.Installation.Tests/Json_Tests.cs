using NUnit.Framework;
using ricaun.Revit.Installation.Json;
using System;

namespace ricaun.Revit.Installation.Tests
{
    public class Json_Tests
    {
        class TestClass
        {
            public int Version { get; set; }
            public string Name { get; set; }

            public override string ToString() => this.ToJson();
        }

        const string JsonString = "{\"version\":2026,\"name\":\"Revit 2026\"}";
        static TestClass TestClassInstance = new TestClass
        {
            Version = 2026,
            Name = "Revit 2026"
        };

        [Test]
        public void Json_Test()
        {
            var json = TestClassInstance.ToJson();
            Console.WriteLine(json);
            var deserializedTest = json.FromJson<TestClass>();
            Console.WriteLine(deserializedTest);
            Assert.That(deserializedTest.Version, Is.EqualTo(TestClassInstance.Version));
            Assert.That(deserializedTest.Name, Is.EqualTo(TestClassInstance.Name));
        }

        [Test]
        public void Json_Test_Deserialize()
        {
            var deserializedTest = JsonString.FromJson<TestClass>();
            Console.WriteLine(deserializedTest);
            Assert.That(deserializedTest.Version, Is.EqualTo(TestClassInstance.Version));
            Assert.That(deserializedTest.Name, Is.EqualTo(TestClassInstance.Name));
        }

        [Test]
        public void Json_Test_Serialize()
        {
            var serializedTest = TestClassInstance.ToJson();
            var deserializedTest = serializedTest.FromJson<TestClass>();
            var serializedTestAgain = deserializedTest.ToJson();
            Console.WriteLine(serializedTestAgain);
            Assert.That(serializedTest, Is.EqualTo(serializedTestAgain));
        }

        [Test]
        public void JsonExtension_JsonService()
        {
            Console.WriteLine(JsonExtension.JsonService);
        }

        IJsonService JsonService => new JsonService();

        [Test]
        public void JsonService_Deserialize()
        {
            var jsonService = JsonService;
            var deserializedTest = jsonService.Deserialize<TestClass>(JsonString);
            Console.WriteLine(deserializedTest);
            Assert.That(deserializedTest.Version, Is.EqualTo(TestClassInstance.Version));
            Assert.That(deserializedTest.Name, Is.EqualTo(TestClassInstance.Name));
        }

        [Test]
        public void JsonService_Serialize()
        {
            var jsonService = JsonService;
            var serializedTest = jsonService.Serialize(TestClassInstance);
            var deserializedTest = jsonService.Deserialize<TestClass>(serializedTest);
            var serializedTestAgain = jsonService.Serialize(deserializedTest);
            Console.WriteLine(serializedTestAgain);
            Assert.That(serializedTest, Is.EqualTo(serializedTestAgain));
        }
    }
}