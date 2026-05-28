using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class StationaryRotatingSpikeWheelPrefabTests
{
    private const string PrefabPath = "Assets/Prefabs/Hazards/StationaryRotatingSpikeWheel.prefab";

    [Test]
    public void Prefab_HasStationaryHazardStructure()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);

        Assert.That(prefab, Is.Not.Null);
        Assert.That(prefab.GetComponent<Hazard>(), Is.Not.Null);
        Assert.That(prefab.GetComponent<CircleCollider2D>(), Is.Not.Null);
        Assert.That(prefab.GetComponent<Rigidbody2D>(), Is.Not.Null);
        Assert.That(prefab.GetComponent<MovingHazard>(), Is.Null);

        Transform visual = prefab.transform.Find("Visual");

        Assert.That(visual, Is.Not.Null);
        Assert.That(visual.GetComponent<SpriteRenderer>(), Is.Not.Null);
        Assert.That(visual.GetComponent<RotatingObstacleVisual>(), Is.Not.Null);
        Assert.That(visual.GetComponent<Collider2D>(), Is.Null);
    }
}
