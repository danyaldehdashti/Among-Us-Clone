using System.Collections.Generic;
using UnityEngine;

namespace Script.Danyal.MiniGames.Drawing
{
    public class DrawLine : MonoBehaviour
    {
        [SerializeField] private GameObject linePrefabs;
        [SerializeField] private GameObject currentLine;

        [SerializeField] private LineRenderer lineRenderer;

        [SerializeField] private EdgeCollider2D edgeCollider2D;

        [SerializeField] private List<Vector2> fingerposation;
        void Start()
        {
        
        }
        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                CraeteLine();
            }

            if (Input.GetMouseButton(0))
            {
                Vector2 tempfingerpos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                if (Vector2.Distance(tempfingerpos, fingerposation[fingerposation.Count - 1]) > 0.1f) 
                {
                    UpdateLine(tempfingerpos);
                }
            }
        }

        void CraeteLine()
        {
            currentLine = Instantiate(linePrefabs, Vector3.zero, Quaternion.identity);
            lineRenderer = currentLine.GetComponent<LineRenderer>();
            edgeCollider2D = currentLine.GetComponent<EdgeCollider2D>();
            fingerposation.Clear();
            fingerposation.Add(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            fingerposation.Add(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            lineRenderer.SetPosition(0,fingerposation[0]);
            lineRenderer.SetPosition(1,fingerposation[1]);
            edgeCollider2D.points = fingerposation.ToArray();
        }

        void UpdateLine(Vector2 newfingerposation)
        {
            fingerposation.Add(newfingerposation);
            lineRenderer.positionCount++;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, newfingerposation);
            edgeCollider2D.points = fingerposation.ToArray();
        }

        public void DestroyedLins()
        {
            
        }
    }
}
