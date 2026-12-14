using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace VRSL.EditorScripts
{
    [CreateAssetMenu(menuName = "VRSL/Fixture Manager")]
    public class FixtureManager : ScriptableObject
    {
        public List<FixtureInfo> Fixtures = new List<FixtureInfo>(Array.Empty<FixtureInfo>());

        private static FixtureManager instance;

        public static FixtureManager GetInstance()
        {
            // ensure all initialized

            if (instance == null)
            {
                // process all fixtures
                UpdateFixtures();
            }
            
            // only then return instance
            return instance;
        }

        public FixtureManager()
        {
            instance = this;
        }
        
        // TODO: on assembly reload make sure all fixtures in the project are assigned!

        public static void UpdateFixtures()
        {
            var managers = GetAllInstances<FixtureManager>()[0];
            
            managers.Fixtures = GetAllInstances<FixtureInfo>();
        }
        
        public static List<T> GetAllInstances<T>() where T : ScriptableObject
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
        
            return guids.Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(so => so != null)
                .ToList();
        }

        public static bool IsValidGuid(string guid, out string reason)
        {
            if (string.IsNullOrEmpty(guid))
            {
                reason = $"'{guid}' is null or empty";
                return false;
            }
            if (string.IsNullOrWhiteSpace(guid))
            {
                reason = $"'{guid}' is null or whitespace";
                return false;
            }

            reason = null;
            return true;
        }

        public static List<string> GetAllFixtureInfoNames()
        {
            return instance.Fixtures.Select(instanceFixture => instanceFixture.name).ToList();
        }

        /// <summary>
        /// Get full list of DMX channels (including coarse, fine, ultra, uber. (If used))
        /// </summary>
        /// <param name="fixtureInfo"></param>
        /// <returns></returns>
        public static List<string> GetFixtureParameterNamesWithQuality(FixtureInfo fixtureInfo)
        {
            var channelNames = new List<string>();
            
            foreach (var fixtureInfoParameter in fixtureInfo.Parameters)
            {
                if (fixtureInfoParameter.fine || fixtureInfoParameter.ultra || fixtureInfoParameter.uber)
                {
                    // We have fine or ultra or uber here
                    channelNames.Add(fixtureInfoParameter.name + " Coarse");
                    if (fixtureInfoParameter.fine) channelNames.Add(fixtureInfoParameter.name + " Fine");
                    if (fixtureInfoParameter.ultra) channelNames.Add(fixtureInfoParameter.name + " Ultra");
                    if (fixtureInfoParameter.uber) channelNames.Add(fixtureInfoParameter.name + " Uber");
                }
                else
                {
                    // Just a channel name
                    channelNames.Add(fixtureInfoParameter.name);
                }
            }

            return channelNames;
        }

        public static int GetFixtureIndexByGuid(string searchGuid)
        {
            var index = -1;

            for (var i = 0; i < instance.Fixtures.Count; i++)
            {
                var instanceFixture = instance.Fixtures[i];
                //string guid;
                //long localId;
                
                //if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(instanceFixture, out guid, out localId)) continue;

                var guid = instanceFixture.GetGuid();
                if (guid == searchGuid)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                throw new Exception($"Failed to find fixture index with guid: '{searchGuid}'");
            }

            return index;
        }

        public static FixtureInfo GetFixtureInfoByGuid(string searchGuid)
        {
            foreach (var instanceFixture in from instanceFixture
                         in GetInstance().Fixtures let guid = instanceFixture.GetGuid() where guid == searchGuid select instanceFixture)
            {
                return instanceFixture;
            }

            throw new Exception($"Failed to find fixture info with guid '{searchGuid}'");
        }
    }

    [CustomEditor(typeof(FixtureManager))]
    public class FixtureManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            var component = (FixtureManager)target;

            if (GUILayout.Button("Get All Fixtures"))
            {
                FixtureManager.UpdateFixtures();
            }
        }
    }
}