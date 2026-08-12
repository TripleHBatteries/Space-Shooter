using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invaders : MonoBehaviour
{
    public Sprite[] animationSprites;
    public float animationTime = 1.0f;
    private SpriteRenderer _spriteRenderer;
    private AudioSource _audioSource;
    private int _animationFrame;
    private ParticleSystem _explosionParticleSys = default;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>(); 
        _audioSource = GetComponent<AudioSource>();
        _explosionParticleSys = GetComponent<ParticleSystem>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), this.animationTime, this.animationTime);
    }

    private void AnimateSprite()
    {
        _animationFrame++;

        if (_animationFrame >= this.animationSprites.Length)
        {
            _animationFrame = 0;
        }

        _spriteRenderer.sprite = this.animationSprites[_animationFrame];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Bullet")
        {
            StartCoroutine(DeactivateAfterSound());
        }
    }

    IEnumerator DeactivateAfterSound()
    {
        gameObject.GetComponent<AudioSource>().Play();
        _spriteRenderer.enabled = false;
        _explosionParticleSys.Play();

        yield return new WaitForSeconds(0.5f);

        gameObject.SetActive(false);
    }
}
