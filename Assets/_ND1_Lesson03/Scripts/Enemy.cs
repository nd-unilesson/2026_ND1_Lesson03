using UnityEngine;

/// <summary>
/// 敵クラス
/// ------------------------
/// ・動き
/// 　- 右から左に等速直線運動
/// 　- 画面外に出ると消える
/// 　- 弾丸に当たると「死亡」
/// </summary>
public class Enemy : MonoBehaviour
{

    void Start()
    {
        
    }


    void Update()
    {
        Movement();

        if( transform.position.x < -15 )
        {   // ★ オブジェクトのx座標が[-15]よりも小さい値になったら...
            Dead();
        }
    }


    /// <summary>
    /// 動くメソッド
    /// </summary>
    public void Movement()
    {
        transform.Translate( -3 * Time.deltaTime, 0, 0 );
    }


    /// <summary>
    /// 消えるメソッド
    /// </summary>
    public void Dead()
    {
        Debug.Log($"[Enemy.cs] { transform.name } が削除されました...");
        Destroy( gameObject );
    }


    /// <summary>
    /// 重なる衝突判定
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"[Enemy.cs] {collision.name} と重なりました。");

        // もし、衝突したオブジェクトのタグが、
        // "Bullet"という文字列と等しい場合は、敵とぶつかった
        if (collision.transform.tag == "Bullet")
        {
            Dead();     // 自分(Enemy)を隠す
        }
    }
}
