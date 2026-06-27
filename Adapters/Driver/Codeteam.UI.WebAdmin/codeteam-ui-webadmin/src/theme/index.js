
import { createTheme } from '@mui/material/styles'
import { purple,green } from '@mui/material/colors'

const themeDefault = createTheme({
    palette: {
      primary: {
        main: purple[500],
      },
      secondary: {
        main: green[500],
      },
    },
  })

  export default themeDefault