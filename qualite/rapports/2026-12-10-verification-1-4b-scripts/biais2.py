import sys, math
sys.argv=['x','none']
exec(open('s16stat.py').read().split("mode=sys.argv[1]")[0])
for a,b in [(1,25000),(25001,225000),(225001,425000),(1000001,1200000),(5000001,5200000)]:
    s1=s2=0;n=0
    for g in range(a,b+1):
        x=X(g,'physique'); s1+=x.z(); s2+=x.z(); n+=1
    se=1/math.sqrt(n)
    print(a,b,'z1 %.4f (%.1f sigma)  z2 %.4f (%.1f sigma)'%(s1/n,s1/n/se,s2/n,s2/n/se))
