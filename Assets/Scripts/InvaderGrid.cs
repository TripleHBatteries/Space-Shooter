using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvaderGrid : MonoBehaviour
{
    public Invaders[] prefabs;

    public int rows = 5;
    public int columns = 10;
    public float space = 0.8f;
    public float speed = 0.3f;

    public GameObject bossShip;
    public GameObject bunkers;
    public GameObject healthBar;
    public AudioSource normalBGM;
    public AudioSource bossBGM;

    private Vector3 _direction = Vector3.right;

    private void Awake()
    {
        normalBGM.Play();
        for (int row = 0; row < this.rows; row++)
        {
            float width = space * (this.columns - 1);
            float height = space * (this.rows - 1);
            Vector2 centering = new Vector2(-width / 2, -height / 2);
            Vector3 rowPos = new Vector3(centering.x, centering.y + (row * space), 0.0f);

            for (int col = 0; col < this.columns; col++)
            {
                Invaders invader = Instantiate(this.prefabs[row], this.transform);
                Vector3 position = rowPos;
                position.x += col * space;
                invader.transform.localPosition = position;

                Debug.Log($"Invader instantiated at position: {position}");
            }
        }
    }

    private void Update()
    {
        this.transform.position += _direction * this.speed * Time.deltaTime;
        Vector3 leftEdge = Camera.main.ViewportToWorldPoint(Vector3.zero);
        Vector3 rightEdge = Camera.main.ViewportToWorldPoint(Vector3.right);

        foreach (Transform invader in this.transform)
        {
            if (!invader.gameObject.activeInHierarchy) 
            {
                continue;  
            }

            if (_direction == Vector3.right && invader.position.x >= (rightEdge.x - 0.4f))
            {
                AdvanceRow();
            }
            else if (_direction == Vector3.left && invader.position.x <= (leftEdge.x + 0.4f))
            {
                AdvanceRow();
            }
        }

        if (AllInvadersInactive())
        {
            gameObject.SetActive(false);
            normalBGM.Stop();
            bossShip.SetActive(true);
            bunkers.SetActive(true);
            healthBar.SetActive(true);
            bossBGM.Play();
            Debug.Log("Boss active");
        }
    }

    private void AdvanceRow()
    {
        _direction.x *= -1.0f;

        Vector3 position = this.transform.position;
        position.y -= 0.2f;
        this.transform.position = position;

        Debug.Log($"Direction changed to: {_direction}, New position: {position}");
    }

    private bool AllInvadersInactive()
    {
        foreach (Transform invader in this.transform)
        {
            if (invader.gameObject.activeInHierarchy)
            {
                return false;
            }
        }
        return true;
    }
}