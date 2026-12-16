using System;
namespace Tehran {
// The playtest has no platform adapter. A store build must supply an authenticated
// verifier and an atomic ledger before it can consume a receipt or reward an ad.
public interface IRewardPlatform {
    void Purchase(string sku,Action<string> receipt);
    void ShowRewarded(Action<string> completionProof);
    void Consume(string receipt);
}
public interface IRewardLedger {
    // Verify with the provider and durably credit this account exactly once.
    void VerifyAndCredit(string account,string product,string proof,Action<bool> committed);
}
public sealed class StoreSession {
    readonly IRewardPlatform platform;
    readonly IRewardLedger ledger;
    readonly string account;
    int serial;
    public bool Busy {get;private set;}
    public StoreSession(IRewardPlatform provider,IRewardLedger service,string player){
        platform=provider;ledger=service;account=player;
    }
    public void Cancel(){serial++;Busy=false;}
    public bool Request(string sku,bool explicitTap){
        bool ad=sku=="rewarded";
        if(!explicitTap||Busy||platform==null||ledger==null||string.IsNullOrWhiteSpace(account)||
            !(ad||sku=="coins_small"||sku=="coins_medium"||sku=="coins_large"))return false;
        int id=++serial;
        Busy=true;
        bool sent=false;
        void Proof(string token){
            if(serial!=id||sent)return;
            sent=true;
            if(string.IsNullOrWhiteSpace(token)){Cancel();return;}
            ledger.VerifyAndCredit(account,sku,token,ok=>{
                if(serial!=id)return;
                Cancel();
                if(ok&&!ad)platform.Consume(token);
            });
        }
        if(ad)platform.ShowRewarded(Proof);else platform.Purchase(sku,Proof);
        return true;
    }
}
[Serializable]
public sealed class BetaStats {
    public int variant,eligibleResults;
    public int firstDay,lastDay,activeDays,returns,replays,dailyRuns,stories,storyWins,shopViews,cosmetics,shareTaps,bonusViews,bonusClaims;
    public void Visit(int day){
        if(day<=lastDay)return;
        if(firstDay==0)firstDay=day;
        lastDay=day;activeDays++;
        returns|=(day-firstDay) switch {1=>1,7=>2,30=>4,_=>0};
    }
    public int runs,finished,errors,frames,slow;
    public void Frame(float seconds,int target=60){frames++;if(seconds>1.32f/target)slow++;}
    public int SlowPercent=>frames>0?(int)(100L*slow/frames):0;
}
}
