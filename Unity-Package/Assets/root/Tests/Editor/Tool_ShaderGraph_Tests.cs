/*
┌──────────────────────────────────────────────────────────────────┐
│  Author: Ulysses Alvarez (https://github.com/Ulysses-Alv)        │
│  Repository: GitHub (https://github.com/Ulysses-Alv/unity-ai-shader-graph)
│  Copyright (c) 2025 Ulysses Alvarez                              │
│  Licensed under the Apache License, Version 2.0.                 │
│  See the LICENSE file in the project root for more information.  │
└──────────────────────────────────────────────────────────────────┘
*/

using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace com.vlys.aishadergraph.Editor.Tests
{
    [TestFixture]
    public class Tool_ShaderGraph_Tests
    {
        private const string TestDirectory = "Assets/Tests_ShaderGraph";
        private const string TestGraphName = "TestGraph";
        private static string TestGraphPath => $"{TestDirectory}/{TestGraphName}.shadergraph";

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Clean up any previous test artifacts
            if (Directory.Exists(TestDirectory))
            {
                AssetDatabase.DeleteAsset(TestDirectory);
            }
            AssetDatabase.Refresh();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            // Clean up test artifacts
            if (Directory.Exists(TestDirectory))
            {
                AssetDatabase.DeleteAsset(TestDirectory);
            }
            AssetDatabase.Refresh();
            yield return null;
        }

        // =====================================================================
        // CREATE TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator CreateShaderGraph_CreatesValidFile()
        {
            // Act
            var result = Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);

            // Wait for asset import
            AssetDatabase.Refresh();
            yield return null;

            // Assert
            Assert.That(result, Does.Contain("[SUCCESS]"), $"Expected SUCCESS but got: {result}");
            Assert.That(result, Does.Contain(TestGraphPath));
            Assert.That(File.Exists(TestGraphPath), Is.True, "ShaderGraph file should exist");

            var shader = AssetDatabase.LoadAssetAtPath<Shader>(TestGraphPath);
            Assert.That(shader, Is.Not.Null, "Shader asset should be loadable");

            yield return null;
        }

        [UnityTest]
        public IEnumerator CreateShaderGraph_FailsIfExists()
        {
            // Arrange: create first
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act: try to create again
            var result = Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);

            // Assert
            Assert.That(result, Does.Contain("[ERROR]"));
            Assert.That(result, Does.Contain("already exists"));

            yield return null;
        }

        [UnityTest]
        public IEnumerator CreateShaderGraph_CreatesDirectoryIfNeeded()
        {
            // Arrange
            var nestedDir = $"{TestDirectory}/Nested/SubFolder";

            // Act
            var result = Tool_ShaderGraph.CreateShaderGraph("NestedGraph", nestedDir);

            // Wait for asset import
            AssetDatabase.Refresh();
            yield return null;

            // Assert
            Assert.That(result, Does.Contain("[SUCCESS]"), $"Expected SUCCESS but got: {result}");
            Assert.That(Directory.Exists(nestedDir), Is.True);
            Assert.That(File.Exists($"{nestedDir}/NestedGraph.shadergraph"), Is.True);

            yield return null;
        }

        // =====================================================================
        // LIST TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator ListShaderGraphs_FindsCreatedGraph()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.ListShaderGraphs();

            // Assert
            Assert.That(result, Does.Contain(TestGraphName), $"Expected {TestGraphName} in: {result}");
            Assert.That(result, Does.Contain(TestGraphPath));

            yield return null;
        }

        // =====================================================================
        // GET DATA TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator GetShaderGraphData_ReturnsGraphInfo()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.GetShaderGraphData(TestGraphPath);

            // Assert
            Assert.That(result, Does.Contain(TestGraphName));
            Assert.That(result, Does.Contain("Nodes"));

            yield return null;
        }

        [UnityTest]
        public IEnumerator GetShaderGraphData_FailsForNonExistentPath()
        {
            // Act
            var result = Tool_ShaderGraph.GetShaderGraphData("Assets/NonExistent.shadergraph");

            // Assert
            Assert.That(result, Does.Contain("[ERROR]"));

            yield return null;
        }

        // =====================================================================
        // NODE TYPE TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator GetAvailableNodeTypes_ReturnsNodeList()
        {
            // Act
            var result = Tool_ShaderGraph.GetAvailableNodeTypes();

            // Assert
            Assert.That(result, Does.Not.Contain("[ERROR]"));
            Assert.That(result, Does.Contain("Available ShaderGraph Node Types"));

            yield return null;
        }

        // =====================================================================
        // PROPERTY TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator AddProperty_AddsToGraph()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.AddProperty(TestGraphPath, "_TestColor", "Color", "Test Color");

            // Wait for save
            AssetDatabase.Refresh();
            yield return null;

            // Assert
            Assert.That(result, Does.Contain("[SUCCESS]"), $"Expected SUCCESS but got: {result}");
            Assert.That(result, Does.Contain("_TestColor"));

            yield return null;
        }

        [UnityTest]
        public IEnumerator AddProperty_FailsForInvalidType()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.AddProperty(TestGraphPath, "_Test", "InvalidType", "Test");

            // Assert
            Assert.That(result, Does.Contain("[ERROR]"));

            yield return null;
        }

        [UnityTest]
        public IEnumerator ListProperties_ShowsAddedProperties()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            Tool_ShaderGraph.AddProperty(TestGraphPath, "_MyFloat", "Float", "My Float");
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.GetShaderGraphProperties(TestGraphPath);

            // Assert
            Assert.That(result, Does.Contain("_MyFloat"), $"Expected _MyFloat in: {result}");
            Assert.That(result, Does.Contain("Float"));

            yield return null;
        }

        [UnityTest]
        public IEnumerator DeleteProperty_RemovesFromGraph()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            Tool_ShaderGraph.AddProperty(TestGraphPath, "_ToDelete", "Float", "To Delete");
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.DeleteProperty(TestGraphPath, "_ToDelete");

            // Assert
            Assert.That(result, Does.Contain("[SUCCESS]"), $"Expected SUCCESS but got: {result}");

            yield return null;
        }

        [UnityTest]
        public IEnumerator DeleteProperty_FailsForNonExistentProperty()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.DeleteProperty(TestGraphPath, "_NonExistent");

            // Assert
            Assert.That(result, Does.Contain("[ERROR]"));

            yield return null;
        }

        // =====================================================================
        // DELETE TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator DeleteShaderGraph_RemovesFile()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            Assert.That(File.Exists(TestGraphPath), Is.True, "File should exist before delete");

            // Act
            var result = Tool_ShaderGraph.DeleteShaderGraph(TestGraphPath);

            // Assert
            Assert.That(result, Does.Contain("[SUCCESS]"), $"Expected SUCCESS but got: {result}");
            Assert.That(File.Exists(TestGraphPath), Is.False, "ShaderGraph file should be deleted");

            yield return null;
        }

        [UnityTest]
        public IEnumerator DeleteShaderGraph_FailsForNonExistentPath()
        {
            // Act
            var result = Tool_ShaderGraph.DeleteShaderGraph("Assets/NonExistent.shadergraph");

            // Assert
            Assert.That(result, Does.Contain("[ERROR]"));

            yield return null;
        }

        // =====================================================================
        // COMPILE TESTS
        // =====================================================================

        [UnityTest]
        public IEnumerator CompilePreview_SucceedsForValidGraph()
        {
            // Arrange
            Tool_ShaderGraph.CreateShaderGraph(TestGraphName, TestDirectory);
            AssetDatabase.Refresh();
            yield return null;

            // Act
            var result = Tool_ShaderGraph.CompilePreview(TestGraphPath);

            // Assert
            Assert.That(result, Does.Contain("[SUCCESS]"), $"Expected SUCCESS but got: {result}");

            yield return null;
        }
    }
}
