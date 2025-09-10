import React, { useState, useEffect, useContext, useRef, useMemo, useCallback } from 'react'

const App = (props) => {
    const [text, settext] = useState('')
    const [db, setdb] = useState('')
    var dbValue = useDebounce(text, 1000)
    const Hoc = withHoc(ChildComp);
    const clickhandler = useCallback(() => {
        console.log('ok')
    }, [])
    return (
        <>
            <div>Hello</div>
            <input type='text' value={text} onChange={(e) => settext(e.target.value)} />
            <input type='text' value={dbValue} />
            <Hoc extra='extra val' />
            <Child1 clickHandler={clickhandler} />
        </>
    )
}

const Child1 = (prop) => {
    return (<>
        <button onClick={prop.clickHandler} >Click</button>
    </>)
}

const ChildComp = React.memo(({ name, age, extra }) => {
    const exp = useMemo(() => age * 1000, [age])
    return (<>
        <p>hello {name} a : {extra}</p>
        <p>{exp}</p>
    </>
    )
})

const useDebounce = (value, delay) => {
    const [v, sv] = useState('')
    useEffect(() => {
        const handler = setTimeout(() => {
            sv(value)
        }, delay)

        return () => {
            clearTimeout(handler)	//	Only one timeout runs at a time, clear all previous one
        }
    }, [value])


    return v;
}

const withHoc = (InputComp) => {
    return (props) => {
        if (true) {
            return <ChildComp name='ok' age='11' extra={props.extra} />
        }
        else {
            return <p>login</p>
        }
    }
}

export default App