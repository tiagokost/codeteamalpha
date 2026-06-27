import { Box } from '@mui/system'
import React from 'react'
import { Typography } from '@mui/material'

const NotFound404 = () => {
    return(
        <Box sx={{ 
            margin: '100' }}>

            <Box>
              <Typography variant="h3" gutterBottom component="div">
                  404
              </Typography>
            </Box>
            <Box>
              <Typography sx={{ maxWidth: '70%'}} variant="h6" gutterBottom component="div">
                Temos um problema, parece que a página que está procurando não existe ou foi excluída.
              </Typography>
            </Box>
        </Box>
        )
    
}

export default NotFound404
