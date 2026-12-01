import sys,collections
W,H=464,508
folder=sys.argv[1]
def L(n): return open(f'{folder}/{n}','rb').read()
for tag in ['6','30']:
    bk=L(f'raw-{tag}-black-464x508.bgra'); wh=L(f'raw-{tag}-white-464x508.bgra'); wg=L(f'raw-{tag}-wgc-464x508.bgra'); pw=L(f'raw-{tag}-pw-464x508.bgra')
    own=L(f'raw-{tag}-own-464x508.mask')
    buckets=collections.Counter(); pbuck=collections.Counter(); n=0; pn=0; dbok=dwok=0; pwok=0
    miss=[]; ys=collections.Counter()
    for p in range(W*H):
        if own[p]: continue
        i=p*4; a=wg[i+3]; n+=1
        db=max(abs(wg[i+c]-bk[i+c]) for c in range(3))
        dw=max(abs(min(255,wg[i+c]+255-a)-wh[i+c]) for c in range(3))
        d=max(db,dw)
        dbok+=db<=2; dwok+=dw<=2
        pwok+= max(abs(pw[i+c]-wh[i+c]) for c in range(3))<=2
        k= 0 if d<=1 else 1 if d<=2 else 2 if d<=4 else 3 if d<=8 else 4
        buckets[k]+=1
        if 3<=a<=250:
            pn+=1; pbuck[k]+=1
        if d>2: ys[p//W]+=1; miss.append((d,p%W,p//W,a,db,dw))
    def pct(c,t): return ' '.join(f'{lab}:{100*c[k]/t:.2f}%' for k,lab in enumerate(['<=1','2','3-4','5-8','>8']))
    print(f'holo {tag}%: composite WGC over black/white vs screen, {n} px: {pct(buckets,n)}')
    print(f'   partial (wgc alpha 3..250) {pn} px: {pct(pbuck,pn)}')
    print(f'   over black <=2 {100*dbok/n:.2f}%, over white <=2 {100*dwok/n:.2f}%, printWindow vs screen-over-white <=2 {100*pwok/n:.2f}%')
    miss.sort(reverse=True)
    print('   worst', miss[:4])
    print('   rows with most misses', ys.most_common(5))
