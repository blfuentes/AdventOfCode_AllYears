module day07_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp
open Microsoft.Z3

open System.Collections.Generic

type Location =
    | Basic of Id: string * X:int * Y: int
    | Reference of Id: string * X:int * Y:int * Ref:string
    | Between of Id: string * Left:string * Right:string

let parseContent (lines: string array) =
    let locations = Dictionary<string,Location list>()
    for line in lines do
        let parts = line.Split(" ")
        let point =
            match parts.Length with
            | 4 -> // Basic type
                let (x, y) = (int(parts[3].Split(",")[0]), int(parts[3].Split(",")[1]))
                Basic(parts[0], x, y)
            | 5 -> // Reference type
                let (x, y) = (int(parts[2].Split(",")[0]), int(parts[2].Split(",")[1]))
                Reference(parts[0], x, y, parts[4])
            | 6 -> // Between type
                Between(parts[0], parts[3], parts[5])
            | _ -> failwith "cannot parse line"
        if locations.ContainsKey(parts[0]) then
            locations[parts[0]] <- locations[parts[0]] @ [point] 
        else
            locations.Add(parts[0], [point])
    locations

let solveLocations(locations: Dictionary<string, Location list>) =
    let definitions = locations.Values |> Seq.collect id |> Seq.toArray

    let allNames = 
        [| yield! locations.Keys
           for d in definitions do
               match d with
               | Basic(id, _, _) -> yield id
               | Reference(id, _, _, ref) -> yield id; yield ref
               | Between(id, left, right) -> yield id; yield left; yield right |]
        |> Array.distinct
    
    // setup z3 solver
    let settings = System.Collections.Generic.Dictionary<string, string>()
    settings.Add("model_validate", "false")
    let ctx = Context(settings)
    let solver = ctx.MkSolver()
    
    // build variables with coordinates
    let vars = Dictionary<string, RealExpr * RealExpr>()
    for name in allNames do
        let xVar = ctx.MkRealConst(name + "_x")
        let yVar = ctx.MkRealConst(name + "_y")
        vars[name] <- (xVar, yVar)
    
    // build dependencies
    for d in definitions do
        try
            match d with
            | Basic(id, x, y) ->
                if vars.ContainsKey id then
                    let (xVar, yVar) = vars[id]
                    solver.Assert(ctx.MkEq(xVar, ctx.MkReal(x)))
                    solver.Assert(ctx.MkEq(yVar, ctx.MkReal(y)))
            | Reference(id, dx, dy, ref) ->
                if vars.ContainsKey id && vars.ContainsKey ref then
                    let (idX, idY) = vars[id]
                    let (refX, refY) = vars[ref]
                    solver.Assert(ctx.MkEq(idX, ctx.MkAdd(refX, ctx.MkReal(dx))))
                    solver.Assert(ctx.MkEq(idY, ctx.MkAdd(refY, ctx.MkReal(dy))))
            | Between(id, left, right) ->
                if vars.ContainsKey id && vars.ContainsKey left && vars.ContainsKey right then
                    let (idX, idY) = vars[id]
                    let (leftX, leftY) = vars[left]
                    let (rightX, rightY) = vars[right]
                    // 2*X = A + B
                    solver.Assert(ctx.MkEq(ctx.MkMul(ctx.MkReal(2), idX), ctx.MkAdd(leftX, rightX)))
                    solver.Assert(ctx.MkEq(ctx.MkMul(ctx.MkReal(2), idY), ctx.MkAdd(leftY, rightY)))
        with
        | _ -> ()
    
    // solve...
    match solver.Check() with
    | Status.SATISFIABLE ->
        let model = solver.Model
        if vars.ContainsKey "X" then
            let (xVar, yVar) = vars["X"]
            let xEval = model.Eval(xVar, false) :?> RatNum
            let yEval = model.Eval(yVar, false) :?> RatNum
            let xVal = int(xEval.Numerator.BigInteger / xEval.Denominator.BigInteger)
            let yVal = int(yEval.Numerator.BigInteger / yEval.Denominator.BigInteger)
            sprintf "%d,%d" xVal yVal
        else
            failwith "X not found"
    | Status.UNSATISFIABLE ->
        failwith "unsatisfiable"
    | _ ->
        failwith "what?"

let execute() =
    //let path = "day07/test_input_07.txt"
    let path = "day07/day07_input.txt"
    let locations = parseContent(LocalHelper.GetLinesFromFile path)
    solveLocations locations