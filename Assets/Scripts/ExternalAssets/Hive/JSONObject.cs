
using MiniJSON;
using System;
using System.Collections.Generic;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a Com2Us asset (for HIVE) so the class here is a placeholder
 * with limited functionality to facilitate code decomps.
 * 
 * This class is a wrapper around MiniJSON.
 */
public class JSONObject
{
    private Dictionary<string, object> json;

    public JSONObject()
    {
        json = new();
    }

    private void AddFieldInternal(string key, object value)
    {
        if (value is JSONObject j)
        {
            throw new Exception("Tried to AddField a JsonObject?");
        }
        else
        {
            json[key] = value;
        }
    }

    public override string ToString()
    {
        return Json.Serialize(json);
    }

    internal void AddField_2(string k, int v) => AddFieldInternal(k, v);
    internal void AddField_3(string k, long v) => AddFieldInternal(k, v);

    internal void AddField_5(string k, string v) => AddFieldInternal(k, v);

    internal void AddField_6(string k, JSONObject v) => AddFieldInternal(k, v.json);
}
