using Neo4j.Driver;
using System;
using System.Threading.Tasks;

namespace Neo4j_Task.DataAccess
{
    public class Neo4jDataAccess : IAsyncDisposable
    {
        private readonly IDriver driver;

        public Neo4jDataAccess()
        {
            driver = GraphDatabase.Driver(
                "neo4j://127.0.0.1:7687",
                AuthTokens.Basic("neo4j", "youssef77")
            );
        }

        // Connect to Neo4j
        public async Task ConnectAsync()
        {
            await driver.VerifyConnectivityAsync();

            Console.WriteLine("Connected to Neo4j successfully!");
        }


        // Q1 - Create Nodes and Relationships
        public async Task CreateGraph()
        {
            await using var session =
                driver.AsyncSession(o => o.WithDatabase("Movies"));

            await session.RunAsync(@"
                MERGE (p1:Person {name: 'Backend Demo Actor'})
                SET p1.born = 2003

                MERGE (p2:Person {name: 'Backend Demo Director'})
                SET p2.born = 1970

                MERGE (m:Movie {title: 'Backend Demo Movie'})
                SET m.released = 2025,
                    m.tagline = 'Created using C#'

                MERGE (p1)-[r:ACTED_IN]->(m)
                SET r.roles = ['Main Actor']

                MERGE (p2)-[d:DIRECTED]->(m)
                SET d.year = 2025
            ");

            Console.WriteLine("Q1: Graph created successfully!");
        }

        // Q2 - Delete Nodes, Relationships and Properties

        public async Task DeleteGraphElements()
        {
            await using var session =
                driver.AsyncSession(o => o.WithDatabase("Movies"));

            await session.RunAsync(@"
                MERGE (p:Person {name: 'Temporary Delete Person'})
                SET p.tempProperty = 'Delete Me'

                MERGE (m:Movie {title: 'Temporary Delete Movie'})
                SET m.tempProperty = 'Delete Me'

                MERGE (p)-[r:TEST_RELATIONSHIP]->(m)
                SET r.note = 'Temporary Relationship'
            ");

            await session.RunAsync(@"
                MATCH (p:Person {name: 'Temporary Delete Person'})
                      -[r:TEST_RELATIONSHIP]->
                      (m:Movie {title: 'Temporary Delete Movie'})

                REMOVE p.tempProperty,
                       m.tempProperty,
                       r.note

                DELETE r

                DETACH DELETE p, m
            ");

            Console.WriteLine(
                "Q2: Properties, Relationship and Nodes deleted successfully!"
            );
        }

        // Q3 - Update Node and Relationship and Properties
        public async Task UpdateGraph()
        {
            await using var session =
                driver.AsyncSession(o => o.WithDatabase("Movies"));

            await session.RunAsync(@"
                MATCH (p:Person {name: 'Backend Demo Actor'})
                SET p.born = 2000
            ");

            await session.RunAsync(@"
                MATCH (m:Movie {title: 'Backend Demo Movie'})
                SET m.tagline = 'Updated using C# Backend'
            ");

            await session.RunAsync(@"
                MATCH (p:Person {name: 'Backend Demo Actor'})
                      -[r:ACTED_IN]->
                      (m:Movie {title: 'Backend Demo Movie'})

                SET r.roles = ['Updated Main Role']
            ");

            Console.WriteLine("Q3: Graph updated successfully!");
        }

        // Q4 - Find Nodes Based on Condition
        public async Task FindNodes()
        {
            await using var session =
                driver.AsyncSession(o => o.WithDatabase("Movies"));

            var result = await session.RunAsync(@"
                MATCH (p:Person)

                WHERE p.born >= 1960
                  AND p.name IS NOT NULL

                RETURN p.name AS name,
                       p.born AS born

                ORDER BY born DESC
                LIMIT 20
            ");

            var records = await result.ToListAsync();

            Console.WriteLine("\n===== Q4: Found Persons =====");

            foreach (var record in records)
            {
                Console.WriteLine(
                    $"Name: {record["name"].As<string>()}, " +
                    $"Born: {record["born"].As<int>()}"
                );
            }
        }

        // =====================================
        // Q5 - Find Relationships Based on
        //      Condition
        // =====================================
        public async Task FindRelationships()
        {
            await using var session =
                driver.AsyncSession(o => o.WithDatabase("Movies"));

            var result = await session.RunAsync(@"
                MATCH (p:Person)-[r]->(m:Movie)

                WHERE type(r) = 'ACTED_IN'
                   OR type(r) = 'DIRECTED'

                RETURN p.name AS person,
                       type(r) AS relationshipType,
                       m.title AS movie,
                       properties(r) AS relationshipProperties

                LIMIT 30
            ");

            var records = await result.ToListAsync();

            Console.WriteLine("\n===== Q5: Found Relationships =====");

            foreach (var record in records)
            {
                Console.WriteLine(
                    $"Person: {record["person"].As<string>()}, " +
                    $"Relationship: {record["relationshipType"].As<string>()}, " +
                    $"Movie: {record["movie"].As<string>()}, " +
                    $"Properties: {record["relationshipProperties"]}"
                );
            }
        }

        // Show Created Demo Graph
        public async Task ShowFinalData()
        {
            await using var session =
                driver.AsyncSession(o => o.WithDatabase("Movies"));

            var result = await session.RunAsync(@"
                MATCH (p:Person)-[r]->(m:Movie)

                WHERE p.name STARTS WITH 'Backend Demo'

                RETURN p.name AS person,
                       type(r) AS relationship,
                       m.title AS movie
            ");

            var records = await result.ToListAsync();

            Console.WriteLine("\n===== Final Demo Graph =====");

            foreach (var record in records)
            {
                Console.WriteLine(
                    $"{record["person"].As<string>()} " +
                    $"--[{record["relationship"].As<string>()}]--> " +
                    $"{record["movie"].As<string>()}"
                );
            }
        }

        // Close Connection
        public async ValueTask DisposeAsync()
        {
            await driver.DisposeAsync();
        }
    }
}
