"""Aggregate one opt-in local diagnostic export per installation. No network."""
import argparse
import json
from pathlib import Path
from datetime import datetime, timezone, timedelta

def summarize(rows, today):
    def ratio(a,b):
        return f"{a}/{b} ({100*a/b:.1f}%)" if b else "no eligible observations"
    results = {}
    for variant in (1,2):
        group = [r for r in rows if r.get("variant")==variant and 0<r.get("firstDay",0)<=today]
        def total(key):
            return sum(r.get(key,0) for r in group)
        metrics = {"installs":len(group),"retry per start":ratio(total("replays"),total("runs")),
                   "promo starts per eligible result":ratio(total("bonusViews"),total("eligibleResults")),
                   "claims per start":ratio(total("bonusClaims"),total("bonusViews")),
                   "story wins per story":ratio(total("storyWins"),total("stories")),
                   "shop purchases per visit":ratio(total("cosmetics"),total("shopViews"))}
        for bit,day in enumerate((1,7,30)):
            eligible=[r for r in group if today>r["firstDay"]+day and r["lastDay"]>=r["firstDay"]]
            metrics[f"D{day} observed"]=ratio(sum(bool(r["returns"]&(1<<bit)) for r in eligible),len(eligible))
        results[variant]=metrics
    return results

if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("exports",nargs="+",type=Path)
    args=parser.parse_args()
    today=datetime.now(timezone(timedelta(hours=3,minutes=30))).date().toordinal()-1
    print(json.dumps(summarize([json.loads(f.read_text()) for f in args.exports],today),indent=2))
