using System;
using BepInEx;
using UnityEngine;

[BepInPlugin("lottawotta.hollowknight.geomagnet", "Geo Magnet", "1.0.0")]
public class GeoMagnetPlugin : BaseUnityPlugin
{
    private bool _enabled = true;
    private float _nextScan;
    private GeoControl[] _geos = new GeoControl[0];
    private string _status = "";
    private float _statusUntil;
    private GUIStyle _style;
    private bool _styleReady;
    private Font _font;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F6))
        {
            _enabled = !_enabled;
            _status = _enabled ? "Geo Magnet: ON" : "Geo Magnet: OFF";
            _statusUntil = Time.realtimeSinceStartup + 2f;
        }

        if (!_enabled) return;

        HeroController hero = HeroController.instance;
        if (hero == null || hero.transform == null) return;

        if (Time.realtimeSinceStartup >= _nextScan)
        {
            _nextScan = Time.realtimeSinceStartup + 0.25f;
            try
            {
                _geos = UnityEngine.Object.FindObjectsByType<GeoControl>(FindObjectsSortMode.None);
            }
            catch
            {
                _geos = new GeoControl[0];
            }
        }

        Vector3 heroPos = hero.transform.position;
        float radius = 10f;
        float speed = 18f;

        for (int i = 0; i < _geos.Length; i++)
        {
            GeoControl geo = _geos[i];
            if (geo == null) continue;
            Transform t = geo.transform;
            if (t == null) continue;

            Vector3 pos = t.position;
            float dx = heroPos.x - pos.x;
            float dy = heroPos.y - pos.y;
            float distSq = dx * dx + dy * dy;
            if (distSq > radius * radius) continue;
            if (distSq < 0.05f) continue;

            float step = speed * Time.deltaTime;
            t.position = Vector3.MoveTowards(pos, heroPos, step);

            Rigidbody2D rb = geo.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }

    private void EnsureStyle()
    {
        if (_styleReady) return;
        try
        {
            _font = Font.CreateDynamicFontFromOSFont(new string[] { "Arial", "Segoe UI", "Tahoma" }, 14);
        }
        catch
        {
            _font = GUI.skin.font;
        }
        _style = new GUIStyle(GUI.skin.label);
        _style.font = _font;
        _style.fontSize = 14;
        _style.normal.textColor = new Color(1f, 0.95f, 0.75f);
        _style.fontStyle = FontStyle.Bold;
        _styleReady = true;
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(_status) || Time.realtimeSinceStartup > _statusUntil) return;
        EnsureStyle();
        GUI.Label(new Rect(24, 24, 500, 30), _status, _style);
    }
}
