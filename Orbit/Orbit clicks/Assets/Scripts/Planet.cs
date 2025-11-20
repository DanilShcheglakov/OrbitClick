using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using SplineMesh;

public class Planet : MonoBehaviour
{
    private const int LoopContant = -1;

    [SerializeField] float _durationRotation;

    private float onOrbitPosition = 0f;
    Vector3 _rotationAxisTarget = Vector3.up * 180f;

    public float OnOrbitPosition => onOrbitPosition;

    private void Start()
    {
        transform.DORotate(_rotationAxisTarget, _durationRotation, RotateMode.FastBeyond360)
            .SetLoops(LoopContant, LoopType.Incremental)
            .SetEase(Ease.Linear);
    }

    public void Move(Vector3 newPosition, float CurrentOrbitPosition)
    {
        onOrbitPosition = CurrentOrbitPosition;
        transform.localPosition  = newPosition;
    }

    public Planet SetStartPos(float _currentPosition)
    {
        onOrbitPosition = _currentPosition;
        return this;    
    }

    public Planet Activate()
    {
        gameObject.SetActive(true);
        return this;
    }

    public Planet Deactivate() 
    {
        gameObject.SetActive(false);
        return this;
    }
}
