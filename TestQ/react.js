import { useState, useEffect, useRef, useContext, createContext, useCallback } from 'react'

export default function App() {
    const [v, sv] = useState('')
    const [d, sd] = useState('');
    const [t, st] = useState(true);   // HOC

    const [theme, setTheme] = useState('dark');
    const toggleTheme = () => setTheme((p) => p == 'light' ? 'dark' : 'light');

    const handler = (e) => {
        sv(e.target.value);
        st((p) => !p)
        if (t) {
            inputRef.current.value = "cccccc";
        }
        else {
            inputRef.current.value = "ddddddd";
        }
    }

    useEffect(() => {
        const h = setTimeout(() => {
            sd(v)
        }, 500)

        return () => {
            clearTimeout(h)
        }
    }, [v])

    const inputRef = useRef(null);
    const AuthSmallComp = withAuth(smallComp);
    const buttonClick = useCallback(() => {
        inputRef.current.value = 'rrrr'
    }, [])
    return (
        <>
            <div>
                Program to show debounce effect
                <hr />
                Input : <input type='text' name='v' value={v} onChange={handler} />
                <br />
                Debounce Value : {d}
                <br />
                Second Input : <input ref={inputRef} type='text' name='v1' />
                <br />

                <button text='xx' onClick={buttonClick} >use callback</button>
                <AuthSmallComp name='xxx' />
                <br />
                <div>
                    <themeContext.Provider value={{ theme, toggleTheme }}>
                        <themeConsumer />
                    </themeContext.Provider>
                </div>

            </div>
        </>
    )
}

const smallComp = (props) => {
    return <div>small comp - {props.name} y={props.otherProp} </div>
}

const withAuth = (InputComp) => {
    return (props) => {
        var x = { ...props }
        return <InputComp name='x' otherProp="other value" />
    }
}

const themeConsumer = () => {
    const { theme, toggleTheme } = useContext(themeContext);
    return (
        <div>
            <p>context</p>
            {themeProp.theme == 'dark' && <p>Dark</p>}
            <br />
            {themeProp.theme == 'light' && <p>Light</p>}
            <div></div>
            <div>
                <button onclick={toggleTheme} />
            </div>
        </div>)
}
const themeContext = createContext({
    theme: 'light',
    toggleTheme: () => { }
})


